using System.Security.Cryptography;
using System.Text;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;

if (args.Length != 1 || !Uri.TryCreate(args[0], UriKind.Absolute, out Uri? nodeUri))
{
    Console.Error.WriteLine("Usage: CreatorNetwork.MuseumPublisher <creator-node-base-uri>");
    return 2;
}

if (nodeUri is null)
    return 2;

const string publicationId = "museum-gallery-demo";
const string publisherId = "publisher:museum";
const string rightsHolderId = "rights-holder:museum";
const string workId = "work:museum:statue";
const string originalAssetId = "content:museum:statue-original-v1";
const string alternativeAssetId = "content:museum:statue-low-poly-v1";

DateTimeOffset now = DateTimeOffset.UtcNow;
byte[] originalBytes = Encoding.UTF8.GetBytes(
    """{"demo":"restricted original source representation","work":"museum-statue","note":"The consumer must not fetch this asset for Embed."}""");
byte[] alternativeBytes = Encoding.UTF8.GetBytes(
    """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 240 160" role="img" aria-label="Museum-approved simplified sculpture representation"><rect width="240" height="160" rx="12" fill="#101b30"/><path d="M120 25 148 58 140 108 120 132 100 108 92 58Z" fill="#8bded6" stroke="#d2fff7" stroke-width="3"/><path d="M92 58 75 78 100 108M148 58 165 78 140 108" fill="none" stroke="#d2fff7" stroke-width="3"/><path d="M80 136H160" stroke="#a997ff" stroke-width="6" stroke-linecap="round"/></svg>""");

using var http = new HttpClient();
var client = new CreatorNodeClient(http, nodeUri);

MediaAssetDescriptor original = await client.UploadAsync(
    originalAssetId,
    "application/json",
    _ => ValueTask.FromResult<Stream>(new MemoryStream(originalBytes)),
    originalBytes.Length,
    Convert.ToHexString(SHA256.HashData(originalBytes)).ToLowerInvariant());

MediaAssetDescriptor approvedAlternative = await client.UploadAsync(
    alternativeAssetId,
    "image/svg+xml",
    _ => ValueTask.FromResult<Stream>(new MemoryStream(alternativeBytes)),
    alternativeBytes.Length,
    Convert.ToHexString(SHA256.HashData(alternativeBytes)).ToLowerInvariant());

var sourceProvenance = new ProvenanceRecord(
    "provenance:museum:scan-v1",
    original.AssetId,
    publisherId,
    rightsHolderId,
    "capture",
    now,
    new[] { new ProvenanceReference(ProvenanceReferenceKind.RealWorldReferent, "object:museum:statue") },
    new[] { "Captured the museum-held sculpture as a source artifact." },
    "Museum capture workflow",
    "1.0",
    ProvenanceOriginatorStatus.Claimed);

var alternativeProvenance = new ProvenanceRecord(
    "provenance:museum:approved-low-poly-v1",
    approvedAlternative.AssetId,
    publisherId,
    rightsHolderId,
    "authorized-representation",
    now,
    new[]
    {
        new ProvenanceReference(ProvenanceReferenceKind.DigitalWork, workId),
        new ProvenanceReference(ProvenanceReferenceKind.ContentArtifact, original.AssetId)
    },
    new[] { "Created the museum-approved low-complexity representation." },
    "Museum representation workflow",
    "2.1",
    ProvenanceOriginatorStatus.Claimed);

var originalRights = new RightsDeclaration(
    "rights:museum:statue-original-v1",
    original.AssetId,
    rightsHolderId,
    new[] { RightsAction.Display });

var alternativeRights = new RightsDeclaration(
    "rights:museum:statue-low-poly-v1",
    approvedAlternative.AssetId,
    rightsHolderId,
    new[] { RightsAction.Display, RightsAction.Embed },
    RightsDeclarationStatus.Asserted,
    "license:museum:approved-external-representation",
    "audience:public",
    "territory:worldwide",
    now,
    now.AddDays(30));

var offer = new RepresentationOffer(
    "offer:museum:gallery-centerpiece:v1",
    publisherId,
    workId,
    original.AssetId,
    approvedAlternative.AssetId,
    "gallery.centerpiece",
    alternativeProvenance.RecordId,
    alternativeRights.DeclarationId,
    "mesh.static.low-poly");

var publication = new ChannelPublication(
    ChannelPublication.CurrentSchema,
    publicationId,
    new CreatorIdentity(publisherId),
    "Museum Gallery — Source-Approved Representation Demo",
    "A provider-backed publication containing a restricted source, a museum-approved alternative, and publication-carried rights and lineage evidence.",
    "public",
    1,
    now,
    new[]
    {
        new ContentReference(original.AssetId, original.MediaType, original.LengthBytes, original.Sha256),
        new ContentReference(approvedAlternative.AssetId, approvedAlternative.MediaType,
            approvedAlternative.LengthBytes, approvedAlternative.Sha256)
    },
    "Illustrative museum publisher; demo assets are generated for this sample.",
    new[] { originalRights, alternativeRights },
    new[] { sourceProvenance, alternativeProvenance },
    new[] { offer });

IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);
if (errors.Count != 0)
{
    foreach (PublicationValidationError error in errors)
        Console.Error.WriteLine($"{error.Code} ({error.Field}): {error.Message}");
    return 3;
}

await client.PublishAsync(publication);

Console.WriteLine("Museum publication created with rights, provenance, and representation evidence.");
Console.WriteLine($"Publication: {publication.PublicationId}");
Console.WriteLine($"Original source: {original.AssetId} ({original.LengthBytes} bytes, SHA-256 {original.Sha256})");
Console.WriteLine($"Approved alternative: {approvedAlternative.AssetId} ({approvedAlternative.LengthBytes} bytes, SHA-256 {approvedAlternative.Sha256})");
Console.WriteLine($"Rights declarations: {publication.RightsDeclarations.Count}; provenance records: {publication.ProvenanceRecords.Count}; representation offers: {publication.RepresentationOffers.Count}");
Console.WriteLine("The publisher uploaded finalized bytes and published only after both descriptors were returned and the complete manifest passed structural validation.");
return 0;
