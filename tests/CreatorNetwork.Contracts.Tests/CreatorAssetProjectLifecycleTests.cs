using System.Security.Cryptography;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

/// <summary>
/// Composes the existing finalized-media and immutable-project adapters into one
/// end-to-end persistence proof. The bytes are a deterministic test fixture, not
/// output from a specialist renderer or a claim of host authorization.
/// </summary>
public sealed class CreatorAssetProjectLifecycleTests
{
    [Fact]
    public async Task FinalizedAssetCanBeCommittedAndIndependentlyReadBackByDigest()
    {
        string directory = Path.Combine(
            Path.GetTempPath(), "creator-network-lifecycle-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            string mediaDirectory = Path.Combine(directory, "media");
            byte[] finalizedBytes = System.Text.Encoding.UTF8.GetBytes(
                "CreatorNetwork finalized-asset lifecycle fixture v1");

            var uploadStore = new FileMediaStore(mediaDirectory);
            MediaAssetDescriptor descriptor = await uploadStore.PutAsync(
                "asset:lifecycle-final",
                "application/octet-stream",
                new MemoryStream(finalizedBytes),
                finalizedBytes.Length,
                Convert.ToHexString(SHA256.HashData(finalizedBytes)).ToLowerInvariant(),
                CancellationToken.None);

            var repository = new FileCreatorProjectRepository(
                Path.Combine(directory, "projects"),
                new MediaStoreAssetAvailability(uploadStore));

            var revision = new CreatorProjectRevision(
                CreatorProjectRevision.CurrentSchema,
                "project:lifecycle-proof",
                new CreatorIdentity("creator:lifecycle-fixture"),
                "Finalized asset lifecycle proof",
                1,
                null,
                DateTimeOffset.UtcNow,
                new[]
                {
                    new ContentReference(
                        descriptor.AssetId,
                        descriptor.MediaType,
                        descriptor.LengthBytes,
                        descriptor.Sha256)
                });

            CreatorProjectCommitResult committed = await repository.CommitAsync(
                new CreatorProjectCommitRequest(
                    "host-owner-scope:test-only",
                    "attempt:lifecycle-proof",
                    null,
                    revision));

            Assert.Equal(CreatorProjectCommitStatus.Committed, committed.Status);
            Assert.Equal(1, committed.Receipt!.Revision);

            // Recreate both adapters to ensure the proof crosses process-local caches.
            var independentStore = new FileMediaStore(mediaDirectory);
            var independentRepository = new FileCreatorProjectRepository(
                Path.Combine(directory, "projects"),
                new MediaStoreAssetAvailability(independentStore));

            MediaAssetDescriptor readDescriptor = (await independentStore.GetDescriptorAsync(
                descriptor.AssetId, CancellationToken.None))!;
            Assert.NotNull(readDescriptor);
            Assert.Equal(descriptor.LengthBytes, readDescriptor.LengthBytes);
            Assert.Equal(descriptor.Sha256, readDescriptor.Sha256);

            await using Stream readback = independentStore.OpenRead(descriptor.AssetId)!;
            Assert.NotNull(readback);
            Assert.Equal(descriptor.LengthBytes, readback.Length);
            string readbackDigest = Convert.ToHexString(
                await SHA256.HashDataAsync(readback, CancellationToken.None)).ToLowerInvariant();
            Assert.Equal(descriptor.Sha256, readbackDigest);

            CreatorProjectReadResult history = await independentRepository.ReadAsync(
                "host-owner-scope:test-only",
                "project:lifecycle-proof",
                CancellationToken.None);

            Assert.Equal(CreatorProjectReadStatus.Found, history.Status);
            Assert.Equal(1, history.HeadRevision);
            Assert.Equal(descriptor.AssetId, Assert.Single(history.Revisions).Assets.Single().Id);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class MediaStoreAssetAvailability(FileMediaStore store)
        : ICreatorProjectAssetAvailability
    {
        public async Task<IReadOnlyList<string>> FindMissingAssetsAsync(
            IReadOnlyList<ContentReference> assets,
            CancellationToken cancellationToken = default)
        {
            var missing = new List<string>();
            foreach (ContentReference asset in assets)
            {
                MediaAssetDescriptor? descriptor = await store.GetDescriptorAsync(
                    asset.Id, cancellationToken);
                if (descriptor is null ||
                    !string.Equals(descriptor.MediaType, asset.MediaType, StringComparison.OrdinalIgnoreCase) ||
                    descriptor.LengthBytes != asset.LengthBytes ||
                    !string.Equals(descriptor.Sha256, asset.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    missing.Add(asset.Id);
                }
            }

            return missing;
        }
    }
}
