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
            MediaPlacementUsageEvidencePage firstPage =
                await reopened.ReadPageAsync("publication:episode-1", 1, 1, CancellationToken.None);
            MediaPlacementUsageEvidencePage secondPage =
                await reopened.ReadPageAsync("publication:episode-1", 2, 1, CancellationToken.None);

            Assert.Equal(2, firstPage.TotalCount);
            Assert.Single(firstPage.Records);
            Assert.Single(secondPage.Records);
            Assert.Equal(MediaPlacementUsageEvidenceKind.ResponseCompleted, firstPage.Records[0].Kind);
            Assert.Equal(MediaPlacementUsageEvidenceKind.AuthorizationGranted, secondPage.Records[0].Kind);
            Assert.Equal("request:tv", firstPage.Records[0].RequestId);
            Assert.Equal("publication:episode-1", firstPage.Records[0].PublicationId);
            Assert.Equal("asset:episode-1", firstPage.Records[0].ResourceId);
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
            MediaPlacementUsageEvidencePage page = await sink.ReadPageAsync(
                "publication:missing", 1, 25, CancellationToken.None);
            Assert.Equal(0, page.TotalCount);
            Assert.Empty(page.Records);
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }


    [Fact]
    public async Task PagesArePublicationScopedAndUseStableTieBreakers()
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-usage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var sink = new FileMediaPlacementUsageEvidenceSink(directory);
            DateTimeOffset timestamp = DateTimeOffset.Parse("2026-12-30T12:00:00Z");
            await sink.RecordAsync(CreateEvidence(
                MediaPlacementUsageEvidenceKind.ResponseCompleted, "request:z", timestamp), CancellationToken.None);
            await sink.RecordAsync(CreateEvidence(
                MediaPlacementUsageEvidenceKind.ResponseCompleted, "request:a", timestamp), CancellationToken.None);
            await sink.RecordAsync(CreateEvidence(
                MediaPlacementUsageEvidenceKind.AuthorizationGranted, "request:a", timestamp), CancellationToken.None);
            await sink.RecordAsync(CreateEvidence(
                MediaPlacementUsageEvidenceKind.AuthorizationGranted, "request:other",
                timestamp.AddMinutes(1), "publication:another"), CancellationToken.None);

            MediaPlacementUsageEvidencePage first = await sink.ReadPageAsync(
                "publication:episode-1", 1, 2, CancellationToken.None);
            MediaPlacementUsageEvidencePage second = await sink.ReadPageAsync(
                "publication:episode-1", 2, 2, CancellationToken.None);

            Assert.Equal(3, first.TotalCount);
            Assert.Equal(3, second.TotalCount);
            Assert.Equal(
                new[] { MediaPlacementUsageEvidenceKind.AuthorizationGranted, MediaPlacementUsageEvidenceKind.ResponseCompleted },
                first.Records.Select(record => record.Kind));
            Assert.All(first.Records, record => Assert.Equal("request:a", record.RequestId));
            Assert.Single(second.Records);
            Assert.Equal("request:z", second.Records[0].RequestId);
            Assert.All(first.Records.Concat(second.Records),
                record => Assert.Equal("publication:episode-1", record.PublicationId));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Theory]
    [InlineData("", 1, 10)]
    [InlineData("publication:valid", 0, 10)]
    [InlineData("publication:valid", 1, 0)]
    [InlineData("publication:valid", 1, 201)]
    public async Task ReadPageRejectsInvalidArguments(string publicationId, int page, int pageSize)
    {
        string directory = Path.Combine(Path.GetTempPath(), "creator-network-usage-" + Guid.NewGuid().ToString("N"));
        try
        {
            var sink = new FileMediaPlacementUsageEvidenceSink(directory);
            await Assert.ThrowsAnyAsync<ArgumentException>(() =>
                sink.ReadPageAsync(publicationId, page, pageSize, CancellationToken.None));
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
        DateTimeOffset occurredAtUtc,
        string publicationId = "publication:episode-1") =>
        new(
            kind,
            requestId,
            "actor:experience-host",
            "host:local-demo",
            "experience:gallery",
            "placement:wall-screen",
            "placement:screen",
            publicationId,
            3,
            "asset:episode-1",
            "version:3",
            new string('a', 64),
            RightsAction.Display,
            "audience:public",
            null,
            occurredAtUtc);
}
