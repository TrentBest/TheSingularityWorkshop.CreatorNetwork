using System.Text;
using System.Text.Json;

namespace CreatorNetwork.Node;

/// <summary>
/// Local single-process append-only placement evidence journal. Hosts remain responsible for
/// authenticating creator access before exposing records and for retention, backup, and export.
/// This journal is durable across process restarts, but is not tamper-evident or a distributed log.
/// </summary>
public sealed class FileMediaPlacementUsageEvidenceSink : IMediaPlacementUsageEvidenceSink, IMediaPlacementUsageEvidenceReader
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly string _journalPath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public FileMediaPlacementUsageEvidenceSink(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        string fullDirectory = Path.GetFullPath(directory);
        Directory.CreateDirectory(fullDirectory);
        _journalPath = Path.Combine(fullDirectory, "media-placement-usage.jsonl");
    }

    public async ValueTask RecordAsync(
        MediaPlacementUsageEvidence evidence,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(evidence, JsonOptions);
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await using var stream = new FileStream(
                _journalPath,
                FileMode.Append,
                FileAccess.Write,
                FileShare.Read,
                bufferSize: 16 * 1024,
                FileOptions.Asynchronous | FileOptions.SequentialScan);
            await stream.WriteAsync(payload, cancellationToken);
            await stream.WriteAsync(new byte[] { 0x0A }, cancellationToken);
            await stream.FlushAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Publication-scoped page adapter. This JSONL implementation still scans and sorts
    /// matching records in memory; indexed host stores can push paging into their backend.
    /// Malformed records fail the read rather than silently disappearing.
    /// </summary>
    public async Task<MediaPlacementUsageEvidencePage> ReadPageAsync(
        string publicationId, int page, int pageSize, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(publicationId);
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (pageSize is < 1 or > 200) throw new ArgumentOutOfRangeException(nameof(pageSize));

        long offset = ((long)page - 1) * pageSize;
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(_journalPath))
                return new MediaPlacementUsageEvidencePage(0, Array.Empty<MediaPlacementUsageEvidence>());

            string[] lines = await File.ReadAllLinesAsync(_journalPath, cancellationToken);
            var records = new List<MediaPlacementUsageEvidence>();
            foreach (string line in lines)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (string.IsNullOrWhiteSpace(line))
                    throw new InvalidDataException("Placement usage journal contains an empty record.");
                MediaPlacementUsageEvidence? evidence =
                    JsonSerializer.Deserialize<MediaPlacementUsageEvidence>(line, JsonOptions);
                if (evidence is null)
                    throw new InvalidDataException("Placement usage journal contains an invalid record.");
                if (string.Equals(evidence.PublicationId, publicationId, StringComparison.Ordinal))
                    records.Add(evidence);
            }

            records.Sort(static (left, right) =>
            {
                int occurred = right.OccurredAtUtc.CompareTo(left.OccurredAtUtc);
                if (occurred != 0) return occurred;
                int request = StringComparer.Ordinal.Compare(left.RequestId, right.RequestId);
                return request != 0 ? request : left.Kind.CompareTo(right.Kind);
            });
            int totalCount = records.Count;
            IReadOnlyList<MediaPlacementUsageEvidence> selected = offset >= totalCount
                ? Array.Empty<MediaPlacementUsageEvidence>()
                : records.Skip((int)offset).Take(pageSize).ToArray();
            return new MediaPlacementUsageEvidencePage(totalCount, selected);
        }
        finally { _gate.Release(); }
    }
}
