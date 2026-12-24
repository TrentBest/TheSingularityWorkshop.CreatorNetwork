using System;
using System.Collections.Generic;

namespace CreatorNetwork.Contracts;

/// <summary>
/// Immutable handoff of a Visualize frame-sequence/animatic manifest and its exact frame bytes.
/// This contract does not represent encoded video, capture authority, or publication permission.
/// </summary>
public sealed class VisualizerFrameSequencePackage
{
    private readonly byte[] _unsignedManifestBytes;
    public const string CurrentSchema = "creator-network.visualize-frame-sequence/1";
    public const string VisualizeManifestSchema = "visualize.frame-sequence.v1";
    public const string AnimaticRepresentation = "frame-sequence/animatic-not-video";
    public const string SvgMediaType = "image/svg+xml";

    public VisualizerFrameSequencePackage(
        string schema,
        string manifestSchema,
        string sequenceId,
        string representation,
        int width,
        int height,
        string sourceSceneId,
        string sourceSessionId,
        string sourceRevision,
        string rendererRevision,
        string backendName,
        string backendApi,
        IReadOnlyList<VisualizerFrameSequenceFrameDescriptor>? frames,
        byte[]? unsignedManifestBytes,
        string sequenceSha256)
    {
        Schema = schema ?? string.Empty;
        ManifestSchema = manifestSchema ?? string.Empty;
        SequenceId = sequenceId ?? string.Empty;
        Representation = representation ?? string.Empty;
        Width = width;
        Height = height;
        SourceSceneId = sourceSceneId ?? string.Empty;
        SourceSessionId = sourceSessionId ?? string.Empty;
        SourceRevision = sourceRevision ?? string.Empty;
        RendererRevision = rendererRevision ?? string.Empty;
        BackendName = backendName ?? string.Empty;
        BackendApi = backendApi ?? string.Empty;
        Frames = Snapshot(frames);
        _unsignedManifestBytes = unsignedManifestBytes is null
            ? Array.Empty<byte>()
            : (byte[])unsignedManifestBytes.Clone();
        SequenceSha256 = sequenceSha256 ?? string.Empty;
    }

    private static IReadOnlyList<T> Snapshot<T>(IReadOnlyList<T>? source)
    {
        if (source is null || source.Count == 0)
            return Array.Empty<T>();
        var copy = new T[source.Count];
        for (int i = 0; i < copy.Length; i++)
            copy[i] = source[i];
        return Array.AsReadOnly(copy);
    }

    public string Schema { get; }
    public string ManifestSchema { get; }
    public string SequenceId { get; }
    public string Representation { get; }
    public int Width { get; }
    public int Height { get; }
    public string SourceSceneId { get; }
    public string SourceSessionId { get; }
    public string SourceRevision { get; }
    public string RendererRevision { get; }
    public string BackendName { get; }
    public string BackendApi { get; }
    public IReadOnlyList<VisualizerFrameSequenceFrameDescriptor> Frames { get; }
    /// <summary>Exact UTF-8 bytes of the producer's unsigned manifest used as the sequence-digest prefix.</summary>
    public byte[] UnsignedManifestBytes => (byte[])_unsignedManifestBytes.Clone();
    public string SequenceSha256 { get; }
}

/// <summary>Metadata for one exact SVG frame in a Visualize frame-sequence package.</summary>
public sealed class VisualizerFrameSequenceFrameDescriptor
{
    public VisualizerFrameSequenceFrameDescriptor(
        int frameIndex,
        long presentationTimestampTicks,
        long durationTicks,
        string mediaType,
        long byteLength,
        string sha256)
    {
        FrameIndex = frameIndex;
        PresentationTimestampTicks = presentationTimestampTicks;
        DurationTicks = durationTicks;
        MediaType = mediaType ?? string.Empty;
        ByteLength = byteLength;
        Sha256 = sha256 ?? string.Empty;
    }

    public int FrameIndex { get; }
    public long PresentationTimestampTicks { get; }
    public long DurationTicks { get; }
    public string MediaType { get; }
    public long ByteLength { get; }
    public string Sha256 { get; }
}