using CreatorNetwork.Contracts;
using CreatorNetwork.Node;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class FileMediaPlacementUsageEvidenceSinkTests
{
    [Fact]
    public async Task JournalAppendsAndSurvivesSinkRecreation()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-usage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var first = new FileMediaPlacementUsageEvidenceSink(directory);
            MediaPlacementUsageEvidence authorization = CreateEvidence(
                MediaPlacementUsageEvidenceKind.AuthorizationGranted, "request:tv",
                DateTimeOffset.Parse("2026-12-30T12:00:00Z"));
            MediaPlacementUsageEvidence completion = CreateEvidence(
                MediaPlacementUsageEvidenceKind.ResponseCompleted, "request:tv",
                DateTimeOffset.Parse("2026-12-30T12:00:01Z"));

            await first.RecordAsync(authorization, CancellationToken.None);
            await first.RecordAsync(completion, CancellationToken.None);

            var reopened = new FileMediaPlacementUsageEvidenceSink(directory);
            IReadOnlyList<MediaPlacementUsageEvidence> records =
                await reopened.ReadAllAsync(CancellationToken.None);

            Assert.Equal(2, records.Count);
            Assert.Equal(MediaPlacementUsageEvidenceKind.AuthorizationGranted, records[0].Kind);
            Assert.Equal(MediaPlacementUsageEvidenceKind.ResponseCompleted, records[1].Kind);
            Assert.Equal("request:tv", records[0].RequestId);
            Assert.Equal("publication:episode-1", records[1].PublicationId);
            Assert.Equal("asset:episode-1", records[1].ResourceId);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task MissingJournalReadsAsEmpty()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-usage-" + Guid.NewGuid().ToString("N"));
        try
        {
            var sink = new FileMediaPlacementUsageEvidenceSink(directory);
            Assert.Empty(await sink.ReadAllAsync(CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private static MediaPlacementUsageEvidence CreateEvidence(
        MediaPlacementUsageEvidenceKind kind,
        string requestId,
        DateTimeOffset occurredAtUtc) =>
        new(
            kind,
            requestId,
            "actor:experience-host",
            "host:local-demo",
            "experience:gallery",
            "placement:wall-screen",
            "placement:screen",
            "publication:episode-1",
            3,
            "asset:episode-1",
            "version:3",
            new string('a', 64),
            RightsAction.Display,
            "audience:public",
            null,
            occurredAtUtc);
}
