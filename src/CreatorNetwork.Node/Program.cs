using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection.Extensions;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;

var builder = WebApplication.CreateBuilder(args);
var configuredUrl = builder.Configuration["CREATORNETWORK_URL"];
if (string.IsNullOrWhiteSpace(configuredUrl))
    configuredUrl = "http://127.0.0.1:5080";

if (!Uri.TryCreate(configuredUrl, UriKind.Absolute, out var nodeUri) ||
    nodeUri.Scheme != Uri.UriSchemeHttp ||
    !nodeUri.IsLoopback ||
    !string.IsNullOrEmpty(nodeUri.UserInfo) ||
    nodeUri.AbsolutePath != "/" ||
    !string.IsNullOrEmpty(nodeUri.Query) ||
    !string.IsNullOrEmpty(nodeUri.Fragment))
{
    throw new InvalidOperationException(
        "CREATORNETWORK_URL must be an HTTP loopback origin without credentials, path, query, or fragment.");
}

builder.WebHost.UseUrls(nodeUri.GetLeftPart(UriPartial.Authority));

var dataDirectory = builder.Configuration["CREATORNETWORK_DATA"];
if (string.IsNullOrWhiteSpace(dataDirectory))
    dataDirectory = Path.Combine(Environment.CurrentDirectory, ".creatornetwork-data");

var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    WriteIndented = false,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

builder.Services.TryAddSingleton<ICreatorNetworkAccessPolicy, LoopbackDevelopmentAccessPolicy>();
builder.Services.AddCreatorNetworkNodeStorage(dataDirectory, jsonOptions);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "local-demo", storage = "file-backed" }));

// Loopback-development export only. The manifest is caller-supplied metadata; this
// endpoint proves the referenced finalized bytes exist and match, not that the revision
// was committed under an authenticated creator identity or approved by a destination.
app.MapPost("/v1/world-contributions/packages", async Task<IResult> (
    WorldContributionManifest manifest,
    HttpContext context,
    ICreatorNetworkAccessPolicy accessPolicy,
    FileMediaStore mediaStore,
    CancellationToken cancellationToken) =>
{
    IReadOnlyList<PublicationValidationError> manifestErrors =
        WorldContributionManifestValidator.Validate(manifest);
    if (manifestErrors.Count != 0)
        return Results.BadRequest(new { error = "world_contribution.manifest_invalid", details = manifestErrors });

    foreach (ContentReference asset in manifest.ProjectRevision.Assets)
    {
        if (!await accessPolicy.CanReadAssetAsync(context, asset.Id, cancellationToken))
            return Results.NotFound(new { error = "world_contribution.asset_not_found", assetId = asset.Id });
    }

    try
    {
        var packageBuilder = new WorldContributionPackageBuilder(mediaStore);
        WorldContributionPackage package = await packageBuilder.BuildAsync(manifest, cancellationToken);
        return Results.Ok(package);
    }
    catch (WorldContributionPackageBuildException exception)
    {
        return Results.BadRequest(new { error = "world_contribution.export_failed", details = exception.Errors });
    }
});

app.MapGet("/v1/channels/{publicationId}", async Task<IResult> (
    string publicationId,
    HttpContext context,
    ICreatorNetworkAccessPolicy accessPolicy,
    FilePublicationStore store,
    CancellationToken cancellationToken) =>
{
    if (!await accessPolicy.CanReadPublicationAsync(context, publicationId, cancellationToken))
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    StoredPublication? document = await store.GetDocumentAsync(publicationId, cancellationToken);
    if (document is null)
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    context.Response.Headers["ETag"] = document.ETag;
    if (context.Request.Headers["If-None-Match"].Any(value => string.Equals(value, document.ETag, StringComparison.Ordinal)))
        return Results.StatusCode(StatusCodes.Status304NotModified);

    return Results.Bytes(document.JsonBytes, "application/json; charset=utf-8");
});

app.MapGet("/v1/channels/{publicationId}/revisions/{revision:long}", async Task<IResult> (
    string publicationId,
    long revision,
    HttpContext context,
    ICreatorNetworkAccessPolicy accessPolicy,
    FilePublicationStore store,
    CancellationToken cancellationToken) =>
{
    if (!await accessPolicy.CanReadPublicationAsync(context, publicationId, cancellationToken))
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    StoredPublication? document = await store.GetRevisionAsync(publicationId, revision, cancellationToken);
    if (document is null)
        return Results.NotFound(new { error = "publication.revision_not_found", publicationId, revision });

    context.Response.Headers["ETag"] = document.ETag;
    if (context.Request.Headers["If-None-Match"].Any(value => string.Equals(value, document.ETag, StringComparison.Ordinal)))
        return Results.StatusCode(StatusCodes.Status304NotModified);

    return Results.Bytes(document.JsonBytes, "application/json; charset=utf-8");
});

app.MapPut("/v1/channels/{publicationId}", async Task<IResult> (
    string publicationId,
    ChannelPublication publication,
    HttpContext context,
    ICreatorNetworkAccessPolicy accessPolicy,
    FilePublicationStore store,
    FileMediaStore mediaStore,
    CancellationToken cancellationToken) =>
{
    if (!string.Equals(publicationId, publication.PublicationId, StringComparison.Ordinal))
        return Results.BadRequest(new { error = "publication.id_mismatch", message = "The route identifier must match publicationId in the manifest." });

    IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);
    if (errors.Count != 0)
        return Results.BadRequest(new { error = "publication.invalid", details = errors });

    if (!await accessPolicy.CanWritePublicationAsync(context, publication, cancellationToken))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    IReadOnlyList<PublicationValidationError> bindingErrors =
        await PublicationAssetBindingValidator.ValidateAsync(publication, mediaStore, cancellationToken);
    if (bindingErrors.Count != 0)
        return Results.BadRequest(new { error = "publication.content_unbound", details = bindingErrors });

    var ifMatchHeader = context.Request.Headers[HeaderNames.IfMatch];
    var ifNoneMatchHeader = context.Request.Headers[HeaderNames.IfNoneMatch];
    if (ifMatchHeader.Count > 1 || ifNoneMatchHeader.Count > 1)
        return Results.BadRequest(new { error = "publication.invalid_precondition", message = "Send exactly one value for the selected conditional header." });

    string? ifMatch = ifMatchHeader.Count == 1 ? ifMatchHeader[0] : null;
    string? ifNoneMatch = ifNoneMatchHeader.Count == 1 ? ifNoneMatchHeader[0] : null;
    if (ifMatch is not null && ifNoneMatch is not null)
        return Results.BadRequest(new { error = "publication.invalid_precondition", message = "Send either If-Match or If-None-Match, not both." });

    bool createOnly = string.Equals(ifNoneMatch, "*", StringComparison.Ordinal);
    if (ifNoneMatch is not null && !createOnly)
        return Results.BadRequest(new { error = "publication.invalid_precondition", message = "If-None-Match must be '*'. " });

    if (ifMatch is not null &&
        (ifMatch.Length < 2 ||
         ifMatch[0] != '"' ||
         ifMatch[^1] != '"' ||
         ifMatch.Substring(1, ifMatch.Length - 2).Contains('"') ||
         ifMatch.Contains(',') ||
         ifMatch.StartsWith("W/", StringComparison.Ordinal)))
        return Results.BadRequest(new { error = "publication.invalid_precondition", message = "If-Match must contain one syntactically valid strong ETag." });

    if (ifMatch is null && !createOnly)
        return Results.StatusCode(StatusCodes.Status428PreconditionRequired);

    try
    {
        await store.PutAsync(publication, ifMatch, createOnly, cancellationToken);
        StoredPublication? saved = await store.GetDocumentAsync(publicationId, cancellationToken);
        if (saved is not null)
            context.Response.Headers[HeaderNames.ETag] = saved.ETag;
        return Results.NoContent();
    }
    catch (PublicationPreconditionFailedException)
    {
        return Results.StatusCode(StatusCodes.Status412PreconditionFailed);
    }
    catch (PublicationRevisionConflictException exception)
    {
        return Results.Conflict(new
        {
            error = "publication.revision_conflict",
            publicationId = exception.PublicationId,
            currentRevision = exception.CurrentRevision,
            attemptedRevision = exception.AttemptedRevision
        });
    }
});

app.MapPut("/v1/assets/{assetId}", async Task<IResult> (
    string assetId,
    HttpContext context,
    ICreatorNetworkAccessPolicy accessPolicy,
    FileMediaStore store,
    CancellationToken cancellationToken) =>
{
    if (!await accessPolicy.CanWriteAssetAsync(context, assetId, cancellationToken))
        return Results.StatusCode(StatusCodes.Status403Forbidden);

    string mediaType = context.Request.ContentType ?? string.Empty;
    long? expectedLength = context.Request.ContentLength;
    string? expectedSha256 = context.Request.Headers["X-Content-SHA256"].FirstOrDefault();

    try
    {
        MediaAssetDescriptor descriptor = await store.PutAsync(
            assetId, mediaType, context.Request.Body, expectedLength, expectedSha256, cancellationToken);
        return Results.Created($"/v1/assets/{Uri.EscapeDataString(assetId)}", descriptor);
    }
    catch (MediaAssetAlreadyExistsException)
    {
        return Results.Conflict(new { error = "asset.already_exists", assetId });
    }
    catch (MediaAssetTooLargeException)
    {
        return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
    }
    catch (MediaAssetIntegrityException exception)
    {
        return Results.BadRequest(new { error = "asset.integrity_failed", message = exception.Message });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = "asset.invalid", message = exception.Message });
    }
});

app.MapGet("/v1/assets/{assetId}", async Task<IResult> (
    string assetId,
    HttpContext context,
    ICreatorNetworkAccessPolicy accessPolicy,
    FileMediaStore store,
    CancellationToken cancellationToken) =>
{
    if (!await accessPolicy.CanReadAssetAsync(context, assetId, cancellationToken))
        return Results.NotFound(new { error = "asset.not_found", assetId });

    try
    {
        MediaAssetDescriptor? descriptor = await store.GetDescriptorAsync(assetId, cancellationToken);
        if (descriptor is null)
            return Results.NotFound(new { error = "asset.not_found", assetId });

        string etag = "\"sha256-" + descriptor.Sha256 + "\"";
        context.Response.Headers[HeaderNames.ETag] = etag;
        if (context.Request.Headers[HeaderNames.IfNoneMatch].Any(value =>
                string.Equals(value, etag, StringComparison.Ordinal)))
            return Results.StatusCode(StatusCodes.Status304NotModified);

        FileStream? stream = store.OpenRead(assetId);
        if (stream is null)
            return Results.NotFound(new { error = "asset.not_found", assetId });

        return Results.Stream(stream, contentType: descriptor.MediaType, enableRangeProcessing: true);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = "asset.invalid", message = exception.Message });
    }
});


 // Explicit placement-bound media delivery. The generic asset endpoint above remains a
 // host-policy read path; this route additionally requires a trusted placement authority,
 // an immutable publication revision, a matching resource binding, and byte-level integrity.
 app.MapPost("/v1/placements/assets/{assetId}", async Task<IResult> (
     string assetId,
     MediaPlacementRequest request,
     HttpContext context,
     IServiceProvider services,
     ICreatorNetworkAccessPolicy accessPolicy,
     FilePublicationStore publicationStore,
     FileMediaStore mediaStore,
     CancellationToken cancellationToken) =>
 {
     IMediaPlacementAuthority? authority = services.GetService<IMediaPlacementAuthority>();
     ITrustedMediaPlacementIdentityResolver? identityResolver =
         services.GetService<ITrustedMediaPlacementIdentityResolver>();
     IMediaPlacementUsageEvidenceSink? evidenceSink =
         services.GetService<IMediaPlacementUsageEvidenceSink>();
     if (authority is null || identityResolver is null || evidenceSink is null)
         return Results.Problem(
             statusCode: StatusCodes.Status503ServiceUnavailable,
             title: "placement.host_services_unavailable",
             detail: "This host must configure trusted placement authority, authenticated requester identity, and durable usage evidence.");

     string? authenticatedRequesterId = await identityResolver.ResolveRequesterActorIdAsync(
         context, cancellationToken);
     if (string.IsNullOrWhiteSpace(authenticatedRequesterId) ||
         !string.Equals(authenticatedRequesterId, request.RequesterActorId, StringComparison.Ordinal))
         return Results.StatusCode(StatusCodes.Status403Forbidden);

     if (!string.Equals(assetId, request.ResourceId, StringComparison.Ordinal))
         return Results.NotFound(new { error = "placement.resource_not_found" });

     if (!await accessPolicy.CanReadAssetAsync(context, assetId, cancellationToken))
         return Results.NotFound(new { error = "placement.resource_not_found" });

     try
     {
         StoredPublication? currentPublication = await publicationStore.GetDocumentAsync(
             request.PublicationId, cancellationToken);
         if (currentPublication is null)
             return Results.NotFound(new { error = "placement.publication_not_found" });

         // Rights in an older immutable snapshot must not remain usable after the creator
         // publishes a newer revision that changes or withdraws the grant.
         if (currentPublication.Publication.Revision != request.PublicationRevision)
             return Results.Conflict(new
             {
                 error = "placement.publication_revision_stale",
                 requestedRevision = request.PublicationRevision,
                 currentRevision = currentPublication.Publication.Revision
             });

         StoredPublication? stored = await publicationStore.GetRevisionAsync(
             request.PublicationId, request.PublicationRevision, cancellationToken);
         if (stored is null)
             return Results.NotFound(new { error = "placement.publication_revision_not_found" });

         ContentReference? reference = stored.Publication.Content.FirstOrDefault(item =>
             item is not null && string.Equals(item.Id, assetId, StringComparison.Ordinal));
         if (reference is null)
             return Results.NotFound(new { error = "placement.resource_not_found" });

         MediaAssetDescriptor? descriptor = await mediaStore.GetDescriptorAsync(assetId, cancellationToken);
         if (descriptor is null ||
             !string.Equals(descriptor.AssetId, reference.Id, StringComparison.Ordinal) ||
             !string.Equals(descriptor.MediaType, reference.MediaType, StringComparison.OrdinalIgnoreCase) ||
             (reference.LengthBytes.HasValue && descriptor.LengthBytes != reference.LengthBytes.Value) ||
             string.IsNullOrWhiteSpace(reference.Sha256) ||
             !string.Equals(descriptor.Sha256, reference.Sha256, StringComparison.OrdinalIgnoreCase))
             return Results.NotFound(new { error = "placement.resource_binding_mismatch" });

         MediaPlacementAuthorizationDecision decision = MediaPlacementAuthorizationEvaluator.Evaluate(
             request, stored.Publication, authority, DateTimeOffset.UtcNow);
         if (!decision.IsAuthorized)
             return Results.StatusCode(StatusCodes.Status403Forbidden);

         FileStream? stream = mediaStore.OpenRead(assetId);
         if (stream is null)
             return Results.NotFound(new { error = "placement.resource_not_found" });

         try
         {
             byte[] actualDigest = await System.Security.Cryptography.SHA256.HashDataAsync(
                 stream, cancellationToken);
             string actualSha256 = Convert.ToHexString(actualDigest).ToLowerInvariant();
             if (stream.Length != descriptor.LengthBytes ||
                 !string.Equals(actualSha256, descriptor.Sha256, StringComparison.OrdinalIgnoreCase) ||
                 !string.Equals(actualSha256, request.ContentSha256, StringComparison.OrdinalIgnoreCase))
             {
                 await stream.DisposeAsync();
                 return Results.Problem(
                     statusCode: StatusCodes.Status409Conflict,
                     title: "placement.resource_integrity_failed",
                     detail: "Stored media bytes no longer match the authorized immutable resource binding.");
             }

             stream.Position = 0;

             var evidence = new MediaPlacementUsageEvidence(
                 MediaPlacementUsageEvidenceKind.AuthorizationGranted,
                 decision.RequestId,
                 authenticatedRequesterId,
                 request.HostId,
                 request.ExperienceId,
                 request.PlacementId,
                 request.PlacementKind,
                 decision.PublicationId,
                 decision.PublicationRevision,
                 decision.ResourceId,
                 request.ResourceVersion,
                 actualSha256,
                 request.RequestedAction,
                 request.AudienceScope,
                 request.Territory,
                 DateTimeOffset.UtcNow);

             try
             {
                 await evidenceSink.RecordAsync(evidence, CancellationToken.None);
             }
             catch (Exception exception)
             {
                 await stream.DisposeAsync();
                 app.Logger.LogError(exception,
                     "Placement authorization evidence could not be persisted for request {RequestId}.",
                     decision.RequestId);
                 return Results.Problem(
                     statusCode: StatusCodes.Status503ServiceUnavailable,
                     title: "placement.evidence_unavailable",
                     detail: "The host could not persist the authorization evidence; media was not streamed.");
             }

             context.Response.OnStarting(() =>
             {
                 var started = evidence with
                 {
                     Kind = MediaPlacementUsageEvidenceKind.ResponseStreamingStarted,
                     OccurredAtUtc = DateTimeOffset.UtcNow
                 };
                 return evidenceSink.RecordAsync(started, CancellationToken.None).AsTask();
             });

             context.Response.OnCompleted(async () =>
             {
                 var completed = evidence with
                 {
                     Kind = context.RequestAborted.IsCancellationRequested
                         ? MediaPlacementUsageEvidenceKind.ResponseAborted
                         : MediaPlacementUsageEvidenceKind.ResponseCompleted,
                     OccurredAtUtc = DateTimeOffset.UtcNow
                 };

                 try
                 {
                     await evidenceSink.RecordAsync(completed, CancellationToken.None);
                 }
                 catch (Exception exception)
                 {
                     app.Logger.LogError(exception,
                         "Placement response lifecycle evidence could not be persisted for request {RequestId}.",
                         decision.RequestId);
                 }
             });

             context.Response.Headers[HeaderNames.ETag] = "\"sha256-" + actualSha256 + "\"";
             context.Response.Headers["Cache-Control"] = "private, no-store";
            context.Response.Headers["X-CreatorNetwork-Placement-Request"] = decision.RequestId;
             if (!string.IsNullOrWhiteSpace(decision.Attribution))
                 context.Response.Headers["X-CreatorNetwork-Attribution"] = decision.Attribution;

             return Results.Stream(stream, contentType: descriptor.MediaType, enableRangeProcessing: false);
         }
         catch
         {
             await stream.DisposeAsync();
             throw;
         }
     }
     catch (ArgumentException exception)
     {
         return Results.BadRequest(new { error = "placement.request_invalid", message = exception.Message });
     }
 });
 

// Creator-authorized usage history is scoped to one publication. The host policy must
// authorize the caller for that publication before the journal is read or paged.
app.MapGet("/v1/channels/{publicationId}/usage", async Task<IResult> (
    string publicationId,
    int? page,
    int? pageSize,
    HttpContext context,
    IServiceProvider services,
    ICreatorNetworkAccessPolicy accessPolicy,
    FilePublicationStore publicationStore,
    CancellationToken cancellationToken) =>
{
    int requestedPage = page ?? 1;
    int requestedPageSize = pageSize ?? 50;
    if (requestedPage < 1 || requestedPageSize is < 1 or > 200)
        return Results.BadRequest(new
        {
            error = "placement_usage.invalid_pagination",
            message = "page must be positive and pageSize must be between 1 and 200."
        });

    if (!await accessPolicy.CanReadPublicationAsync(context, publicationId, cancellationToken))
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    if (await publicationStore.GetDocumentAsync(publicationId, cancellationToken) is null)
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    StoredPublication? publication = await publicationStore.GetDocumentAsync(publicationId, cancellationToken);
    if (publication is null)
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    ICreatorMediaPlacementUsageHistoryAuthority? historyAuthority =
        services.GetService<ICreatorMediaPlacementUsageHistoryAuthority>();
    IMediaPlacementUsageEvidenceReader? reader =
        services.GetService<IMediaPlacementUsageEvidenceReader>();
    if (historyAuthority is null || reader is null)
        return Results.Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "placement_usage.host_services_unavailable",
            detail: "This host must configure creator ownership authorization and a durable usage history reader.");

    if (!await historyAuthority.CanReadCreatorUsageHistoryAsync(
            context, publication.Publication.Creator.Id, publicationId, cancellationToken))
        return Results.NotFound(new { error = "publication.not_found", publicationId });

    IReadOnlyList<MediaPlacementUsageEvidence> allRecords =
        await reader.ReadAllAsync(cancellationToken);
    MediaPlacementUsageEvidence[] records = allRecords
        .Where(item => string.Equals(item.PublicationId, publicationId, StringComparison.Ordinal))
        .OrderByDescending(item => item.OccurredAtUtc)
        .ThenBy(item => item.RequestId, StringComparer.Ordinal)
        .ThenBy(item => item.Kind)
        .ToArray();

    int totalCount = records.Length;
    MediaPlacementUsageEvidence[] pageRecords = records
        .Skip((requestedPage - 1) * requestedPageSize)
        .Take(requestedPageSize)
        .ToArray();

    context.Response.Headers[HeaderNames.CacheControl] = "private, no-store";
    return Results.Ok(new
    {
        publicationId,
        page = requestedPage,
        pageSize = requestedPageSize,
        totalCount,
        records = pageRecords
    });
});

 app.Run();


public partial class Program { }
