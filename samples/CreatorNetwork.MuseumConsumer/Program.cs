using System;
using System.Linq;
using System.Text;
using CreatorNetwork.Contracts;
using CreatorNetwork.Authoring;

const string trustedPublisher = "publisher:museum";
const string trustedRightsHolder = "rights-holder:museum";
const string requestedAudience = "audience:public";
const string requestedTerritory = "territory:worldwide";
const string requestedRole = "gallery.centerpiece";
const RightsAction requestedAction = RightsAction.Embed;

ChannelPublication publication;
CreatorNodeClient? client = null;
if (args.Length == 0)
{
    publication = CreateIllustrativePublication();
}
else
{
    if (args.Length != 2 || !Uri.TryCreate(args[0], UriKind.Absolute, out Uri? nodeUri) || nodeUri is null)
    {
        Console.Error.WriteLine("Usage: CreatorNetwork.MuseumConsumer <creator-node-base-uri> <publication-id>");
        return 4;
    }

    client = new CreatorNodeClient(new HttpClient(), nodeUri);
    publication = await client.GetPublicationAsync(args[1]);
}

// All evidence used below comes from the publication being evaluated. In HTTP mode,
// none of the rights, provenance, or representation records are locally substituted.
IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);
if (errors.Count != 0)
{
    foreach (PublicationValidationError error in errors)
        Console.Error.WriteLine($"{error.Code} ({error.Field}): {error.Message}");
    return 1;
}

RepresentationOffer[] matchingOffers = publication.RepresentationOffers
    .Where(item => string.Equals(item.SemanticRole, requestedRole, StringComparison.Ordinal))
    .ToArray();
if (matchingOffers.Length != 1)
{
    Console.Error.WriteLine($"Expected exactly one representation offer for '{requestedRole}', found {matchingOffers.Length}.");
    return 5;
}
RepresentationOffer offer = matchingOffers[0];

RightsDeclaration[] matchingSourceRights = publication.RightsDeclarations
    .Where(item => string.Equals(item.ResourceId, offer.SourceContentId, StringComparison.Ordinal))
    .ToArray();
RightsDeclaration[] matchingAlternativeRights = publication.RightsDeclarations
    .Where(item => string.Equals(item.DeclarationId, offer.RightsDeclarationId, StringComparison.Ordinal))
    .ToArray();
ProvenanceRecord[] matchingAlternativeProvenance = publication.ProvenanceRecords
    .Where(item => string.Equals(item.RecordId, offer.ProvenanceRecordId, StringComparison.Ordinal))
    .ToArray();

if (matchingSourceRights.Length != 1 ||
    matchingAlternativeRights.Length != 1 ||
    matchingAlternativeProvenance.Length != 1)
{
    Console.Error.WriteLine("The selected offer must resolve to exactly one source rights declaration, alternative rights declaration, and provenance record.");
    return 6;
}

RightsDeclaration sourceRights = matchingSourceRights[0];
RightsDeclaration alternativeRights = matchingAlternativeRights[0];
ProvenanceRecord alternativeProvenance = matchingAlternativeProvenance[0];

DateTimeOffset now = DateTimeOffset.UtcNow;
bool hostTrustsPublisher =
    string.Equals(offer.PublisherId, trustedPublisher, StringComparison.Ordinal) &&
    string.Equals(alternativeRights.RightsHolderId, trustedRightsHolder, StringComparison.Ordinal);
bool inValidityWindow =
    (!alternativeRights.ValidFrom.HasValue || now >= alternativeRights.ValidFrom.Value) &&
    (!alternativeRights.ValidUntil.HasValue || now < alternativeRights.ValidUntil.Value);
bool audienceMatches =
    string.IsNullOrEmpty(alternativeRights.AudienceScope) ||
    string.Equals(alternativeRights.AudienceScope, requestedAudience, StringComparison.Ordinal);
bool territoryMatches =
    string.IsNullOrEmpty(alternativeRights.Territory) ||
    string.Equals(alternativeRights.Territory, requestedTerritory, StringComparison.Ordinal);
bool actionGranted =
    alternativeRights.Status == RightsDeclarationStatus.Asserted &&
    alternativeRights.GrantedActions.Contains(requestedAction) &&
    inValidityWindow &&
    audienceMatches &&
    territoryMatches;

if (!hostTrustsPublisher || !actionGranted)
{
    Console.Error.WriteLine("The host did not authorize this representation for the requested action.");
    return 2;
}

if (sourceRights.GrantedActions.Contains(requestedAction) ||
    sourceRights.Status != RightsDeclarationStatus.Asserted)
{
    Console.Error.WriteLine("The fixture does not establish a restricted original source for the requested action.");
    return 3;
}

if (client is not null)
{
    ContentReference[] matchingAlternatives = publication.Content
        .Where(reference => string.Equals(reference.Id, offer.AlternativeContentId, StringComparison.Ordinal))
        .ToArray();
    if (matchingAlternatives.Length != 1)
    {
        Console.Error.WriteLine($"Expected exactly one published alternative reference, found {matchingAlternatives.Length}.");
        return 7;
    }
    ContentReference alternativeReference = matchingAlternatives[0];

    await using var verifiedAlternative = new MemoryStream();
    await client.DownloadVerifiedAsync(alternativeReference, verifiedAlternative);
    string alternativeSvg = Encoding.UTF8.GetString(verifiedAlternative.ToArray());
    if (!alternativeSvg.Contains("<svg", StringComparison.OrdinalIgnoreCase))
    {
        Console.Error.WriteLine("The selected alternative is not the expected SVG representation.");
        return 8;
    }

    Console.WriteLine($"Provider-backed publication retrieved: {publication.PublicationId}");
    Console.WriteLine($"Verified approved representation bytes: {verifiedAlternative.Length}");
    Console.WriteLine("The consumer did not request the restricted original asset.");
}

Console.WriteLine("Museum representation publication validated.");
Console.WriteLine($"Semantic role: {offer.SemanticRole}");
Console.WriteLine($"Selected source-approved alternative: {offer.AlternativeContentId}");
Console.WriteLine($"Evidence records read from publication: {publication.RightsDeclarations.Count} rights, {publication.ProvenanceRecords.Count} provenance, {publication.RepresentationOffers.Count} offers");
Console.WriteLine("Host trust checks remain illustrative; they are not production identity verification or legal rights adjudication.");
return 0;

static ChannelPublication CreateIllustrativePublication()
{
    DateTimeOffset now = DateTimeOffset.UtcNow;
    const string originalId = "content:museum:statue-original-v1";
    const string alternativeId = "content:museum:statue-low-poly-v1";
    const string publisherId = "publisher:museum";
    const string rightsHolderId = "rights-holder:museum";
    const string workId = "work:museum:statue";

    var source = new ProvenanceRecord(
        "provenance:museum:scan-v1",
        originalId,
        publisherId,
        rightsHolderId,
        "capture",
        now,
        new[] { new ProvenanceReference(ProvenanceReferenceKind.RealWorldReferent, "object:museum:statue") },
        new[] { "Captured the museum-held sculpture as a source artifact." },
        "Museum capture workflow",
        "1.0",
        ProvenanceOriginatorStatus.Claimed);

    var alternative = new ProvenanceRecord(
        "provenance:museum:approved-low-poly-v1",
        alternativeId,
        publisherId,
        rightsHolderId,
        "authorized-representation",
        now,
        new[]
        {
            new ProvenanceReference(ProvenanceReferenceKind.DigitalWork, workId),
            new ProvenanceReference(ProvenanceReferenceKind.ContentArtifact, originalId)
        },
        new[] { "Created the museum-approved low-complexity representation." },
        "Museum representation workflow",
        "2.1",
        ProvenanceOriginatorStatus.Claimed);

    var originalRights = new RightsDeclaration(
        "rights:museum:statue-original-v1",
        originalId,
        rightsHolderId,
        new[] { RightsAction.Display });

    var alternativeRights = new RightsDeclaration(
        "rights:museum:statue-low-poly-v1",
        alternativeId,
        rightsHolderId,
        new[] { RightsAction.Display, RightsAction.Embed },
        RightsDeclarationStatus.Asserted,
        "license:museum:approved-external-representation",
        "audience:public",
        "territory:worldwide",
        now.AddMinutes(-1),
        now.AddDays(30));

    var offer = new RepresentationOffer(
        "offer:museum:gallery-centerpiece:v1",
        publisherId,
        workId,
        originalId,
        alternativeId,
        "gallery.centerpiece",
        alternative.RecordId,
        alternativeRights.DeclarationId,
        "mesh.static.low-poly");

    return new ChannelPublication(
        ChannelPublication.CurrentSchema,
        "museum-gallery-demo",
        new CreatorIdentity(publisherId),
        "Museum Gallery — Source-Approved Representation Demo",
        "An in-memory contract illustration.",
        "public",
        1,
        now,
        new[]
        {
            new ContentReference(originalId, "application/json"),
            new ContentReference(alternativeId, "image/svg+xml")
        },
        "Illustrative museum publisher.",
        new[] { originalRights, alternativeRights },
        new[] { source, alternative },
        new[] { offer });
}
