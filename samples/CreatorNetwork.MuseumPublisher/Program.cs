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
const string originalAssetId = "content:museum:statue-original-v1";
const string alternativeAssetId = "content:museum:statue-low-poly-v1";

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

var publication = new ChannelPublication(
    ChannelPublication.CurrentSchema,
    publicationId,
    new CreatorIdentity("creator:museum"),
    "Museum Gallery — Source-Approved Representation Demo",
    "A provider-backed publication containing a restricted source and a distinct museum-approved alternative.",
    "public",
    1,
    DateTimeOffset.UtcNow,
    new[]
    {
        new ContentReference(original.AssetId, original.MediaType, original.LengthBytes, original.Sha256),
        new ContentReference(approvedAlternative.AssetId, approvedAlternative.MediaType,
            approvedAlternative.LengthBytes, approvedAlternative.Sha256)
    },
    "Illustrative museum publisher; demo assets are generated for this sample.");

await client.PublishAsync(publication);

Console.WriteLine("Museum publication created.");
Console.WriteLine($"Publication: {publication.PublicationId}");
Console.WriteLine($"Original source: {original.AssetId} ({original.LengthBytes} bytes, SHA-256 {original.Sha256})");
Console.WriteLine($"Approved alternative: {approvedAlternative.AssetId} ({approvedAlternative.LengthBytes} bytes, SHA-256 {approvedAlternative.Sha256})");
Console.WriteLine("The publisher uploaded finalized bytes and published only after both descriptors were returned.");
return 0;
