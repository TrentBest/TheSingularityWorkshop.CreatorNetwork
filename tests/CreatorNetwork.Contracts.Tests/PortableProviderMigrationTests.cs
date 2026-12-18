using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

/// <summary>
/// A deliberately separate, test-only provider implementation. It consumes only the
/// portable publication contract and verified byte streams; it does not use Creator Node
/// storage classes or the originating provider's on-disk layout.
/// </summary>
public sealed class PortableProviderMigrationTests
{
    [Fact]
    public async Task PublicationAndMediaCanBeImportedIntoAnIndependentProviderImplementation()
    {
        string sourceDirectory = TemporaryDirectory();
        string destinationDirectory = TemporaryDirectory();

        try
        {
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.UseSetting("CREATORNETWORK_DATA", sourceDirectory);
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICreatorNetworkAccessPolicy>();
                    services.AddSingleton<ICreatorNetworkAccessPolicy, AllowAllAccessPolicy>();
                });
            });
            using HttpClient http = factory.CreateClient();
            var origin = new CreatorNodeClient(http, http.BaseAddress!);

            byte[] sourceBytes = "creator-owned source bytes"u8.ToArray();
            byte[] finalBytes = "creator-approved finalized representation"u8.ToArray();
            MediaAssetDescriptor sourceDescriptor = await Upload(origin, "asset:portable:source", "text/plain", sourceBytes);
            MediaAssetDescriptor finalDescriptor = await Upload(origin, "asset:portable:final", "text/plain", finalBytes);
            ContentReference sourceReference = origin.CreateContentReference(sourceDescriptor);
            ContentReference finalReference = origin.CreateContentReference(finalDescriptor);

            DateTimeOffset now = DateTimeOffset.UtcNow;
            var rights = new RightsDeclaration(
                "rights:portable:final",
                finalReference.Id,
                "rights-holder:portable",
                new[] { RightsAction.Display, RightsAction.Embed });
            var provenance = new ProvenanceRecord(
                "provenance:portable:final",
                finalReference.Id,
                "creator:portable",
                "rights-holder:portable",
                "author",
                now,
                new[] { new ProvenanceReference(ProvenanceReferenceKind.ContentArtifact, sourceReference.Id) },
                new[] { "Finalized a creator-approved portable representation." },
                "CreatorNetwork portability probe",
                "1.0",
                ProvenanceOriginatorStatus.Claimed);
            var publication = new ChannelPublication(
                ChannelPublication.CurrentSchema,
                "publication:portable-migration",
                new CreatorIdentity("creator:portable"),
                "Portable creator work",
                "Independent-provider migration fixture.",
                "public",
                1,
                now,
                new[] { sourceReference, finalReference },
                "Creator-selected source and final representation.",
                new[] { rights },
                new[] { provenance });

            await origin.PublishAsync(publication);
            ChannelPublication exportedManifest = await origin.GetPublicationAsync(publication.PublicationId);

            var destination = new IndependentArchiveProvider(destinationDirectory);
            await destination.ImportAsync(exportedManifest, origin);

            // Reopen from a fresh instance to prove the destination is not relying on memory state.
            var reopenedDestination = new IndependentArchiveProvider(destinationDirectory);
            ChannelPublication importedManifest = await reopenedDestination.ReadPublicationAsync(publication.PublicationId);

            Assert.Equal(publication.PublicationId, importedManifest.PublicationId);
            Assert.Equal(publication.Creator.Id, importedManifest.Creator.Id);
            Assert.Equal(publication.Revision, importedManifest.Revision);
            Assert.Equal(publication.Schema, importedManifest.Schema);
            Assert.Equal(publication.Content.Select(item => (item.Id, item.MediaType, item.LengthBytes, item.Sha256)),
                importedManifest.Content.Select(item => (item.Id, item.MediaType, item.LengthBytes, item.Sha256)));
            Assert.Equal(publication.RightsDeclarations.Single().DeclarationId,
                importedManifest.RightsDeclarations.Single().DeclarationId);
            Assert.Equal(publication.ProvenanceRecords.Single().RecordId,
                importedManifest.ProvenanceRecords.Single().RecordId);

            byte[] importedSource = await reopenedDestination.ReadAssetAsync(importedManifest.PublicationId, importedManifest.Content.Single(item => item.Id == sourceReference.Id));
            byte[] importedFinal = await reopenedDestination.ReadAssetAsync(importedManifest.PublicationId, importedManifest.Content.Single(item => item.Id == finalReference.Id));
            Assert.Equal(sourceBytes, importedSource);
            Assert.Equal(finalBytes, importedFinal);
            Assert.Equal(sourceDescriptor.Sha256, Digest(importedSource));
            Assert.Equal(finalDescriptor.Sha256, Digest(importedFinal));
        }
        finally
        {
            if (Directory.Exists(sourceDirectory))
                Directory.Delete(sourceDirectory, recursive: true);
            if (Directory.Exists(destinationDirectory))
                Directory.Delete(destinationDirectory, recursive: true);
        }
    }

    private static async Task<MediaAssetDescriptor> Upload(
        CreatorNodeClient client, string id, string mediaType, byte[] bytes) =>
        await client.UploadAsync(
            id,
            mediaType,
            _ => ValueTask.FromResult<Stream>(new MemoryStream(bytes, writable: false)),
            bytes.Length,
            Digest(bytes));

    private static string Digest(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static string TemporaryDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), "creator-network-portability-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private sealed class IndependentArchiveProvider
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private readonly string _root;

        public IndependentArchiveProvider(string root)
        {
            _root = Path.GetFullPath(root);
            Directory.CreateDirectory(_root);
        }

        public async Task ImportAsync(ChannelPublication publication, CreatorNodeClient origin)
        {
            ArgumentNullException.ThrowIfNull(publication);
            ArgumentNullException.ThrowIfNull(origin);
            IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);
            if (errors.Count != 0)
                throw new InvalidDataException("The imported publication is invalid: " +
                    string.Join("; ", errors.Select(error => error.Message)));

            string target = GetPublicationDirectory(publication.PublicationId);
            if (Directory.Exists(target))
                throw new InvalidOperationException("The independent provider imports publications create-only.");

            string staging = target + "." + Guid.NewGuid().ToString("N") + ".staging";
            Directory.CreateDirectory(Path.Combine(staging, "assets"));
            try
            {
                foreach (ContentReference reference in publication.Content)
                {
                    if (!reference.LengthBytes.HasValue || string.IsNullOrWhiteSpace(reference.Sha256))
                        throw new InvalidDataException($"Asset '{reference.Id}' lacks finalized length/digest metadata.");

                    string assetPath = Path.Combine(staging, "assets", reference.Sha256.ToLowerInvariant() + ".blob");
                    await using var output = new FileStream(assetPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    await origin.DownloadVerifiedAsync(reference, output);
                    await output.FlushAsync();
                }

                byte[] manifest = JsonSerializer.SerializeToUtf8Bytes(publication, JsonOptions);
                await File.WriteAllBytesAsync(Path.Combine(staging, "publication.json"), manifest);
                Directory.Move(staging, target);
            }
            finally
            {
                if (Directory.Exists(staging))
                    Directory.Delete(staging, recursive: true);
            }
        }

        public async Task<ChannelPublication> ReadPublicationAsync(string publicationId)
        {
            string path = Path.Combine(GetPublicationDirectory(publicationId), "publication.json");
            byte[] bytes = await File.ReadAllBytesAsync(path);
            ChannelPublication? publication = JsonSerializer.Deserialize<ChannelPublication>(bytes, JsonOptions);
            if (publication is null ||
                !string.Equals(publication.PublicationId, publicationId, StringComparison.Ordinal) ||
                PublicationValidator.Validate(publication).Count != 0)
                throw new InvalidDataException("The independent provider stored an invalid publication manifest.");
            return publication;
        }

        public async Task<byte[]> ReadAssetAsync(string publicationId, ContentReference reference)
        {
            if (!reference.LengthBytes.HasValue || string.IsNullOrWhiteSpace(reference.Sha256))
                throw new InvalidDataException("The imported content reference lacks finalized integrity metadata.");

            string path = Path.Combine(
                GetPublicationDirectory(publicationId),
                "assets",
                reference.Sha256.ToLowerInvariant() + ".blob");
            byte[] bytes = await File.ReadAllBytesAsync(path);
            if (bytes.LongLength != reference.LengthBytes.Value ||
                !string.Equals(Digest(bytes), reference.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Imported asset '{reference.Id}' failed independent integrity verification.");
            return bytes;
        }

        private string GetPublicationDirectory(string publicationId) =>
            Path.Combine(_root, Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(publicationId))).ToLowerInvariant());
    }

    private sealed class AllowAllAccessPolicy : ICreatorNetworkAccessPolicy
    {
        public ValueTask<bool> CanReadPublicationAsync(
            HttpContext context, string publicationId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);

        public ValueTask<bool> CanWritePublicationAsync(
            HttpContext context, ChannelPublication publication, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);

        public ValueTask<bool> CanReadAssetAsync(
            HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);

        public ValueTask<bool> CanWriteAssetAsync(
            HttpContext context, string assetId, CancellationToken cancellationToken) =>
            ValueTask.FromResult(true);
    }
}
