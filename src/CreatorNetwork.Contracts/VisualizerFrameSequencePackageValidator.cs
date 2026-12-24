using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;

namespace CreatorNetwork.Contracts;

/// <summary>Validates exact Visualize frame-sequence bytes before CreatorNetwork ingestion.</summary>
/// <remarks>An empty result means structurally and cryptographically valid input, not trusted authorship or publication authorization.</remarks>
public static class VisualizerFrameSequencePackageValidator
{
    /// <summary>Validates package metadata, each exact SVG frame, and the producer's length-framed sequence digest.</summary>
    public static IReadOnlyList<PublicationValidationError> Validate(
        VisualizerFrameSequencePackage? package,
        IReadOnlyList<byte[]>? frameBytes)
    {
        if (package is null)
            return new[] { new PublicationValidationError("visualize.package.required", "$", "A Visualize frame-sequence package is required.") };

        var errors = new List<PublicationValidationError>();
        AddIf(errors, package.Schema != VisualizerFrameSequencePackage.CurrentSchema,
            "visualize.package.schema", "schema", "Unsupported CreatorNetwork frame-sequence package schema.");
        AddIf(errors, package.ManifestSchema != VisualizerFrameSequencePackage.VisualizeManifestSchema,
            "visualize.manifest.schema", "manifestSchema", "Unsupported Visualize manifest schema.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.SequenceId), "visualize.sequence.id", "sequenceId", "A stable sequence identity is required.");
        AddIf(errors, package.Representation != VisualizerFrameSequencePackage.AnimaticRepresentation,
            "visualize.representation.unsupported", "representation", "Only the explicitly labelled frame-sequence/animatic-not-video representation is accepted.");
        AddIf(errors, package.Width <= 0, "visualize.dimensions.invalid", "width", "Frame width must be positive.");
        AddIf(errors, package.Height <= 0, "visualize.dimensions.invalid", "height", "Frame height must be positive.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.SourceSceneId), "visualize.provenance.scene", "sourceSceneId", "Source scene identity is required.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.SourceSessionId), "visualize.provenance.session", "sourceSessionId", "Source session identity is required.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.SourceRevision), "visualize.provenance.revision", "sourceRevision", "Source revision is required.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.RendererRevision), "visualize.provenance.renderer", "rendererRevision", "Renderer revision is required.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.BackendName), "visualize.backend.name", "backendName", "Renderer backend identity is required.");
        AddIf(errors, string.IsNullOrWhiteSpace(package.BackendApi), "visualize.backend.api", "backendApi", "Renderer backend API identity is required.");
        AddIf(errors, package.UnsignedManifestBytes.Length == 0, "visualize.manifest.empty", "unsignedManifestBytes", "Exact unsigned manifest bytes are required.");
        AddIf(errors, !IsSha256(package.SequenceSha256), "visualize.sequence.digest.format", "sequenceSha256", "Sequence SHA-256 must be 64 lowercase hexadecimal characters.");
        AddIf(errors, package.Frames.Count == 0, "visualize.frames.empty", "frames", "At least one frame is required.");
        AddIf(errors, frameBytes is null || frameBytes.Count != package.Frames.Count,
            "visualize.frames.byte_count", "frameBytes", "Supply exactly one byte array for every declared frame.");

        long previousEnd = 0;
        bool intervalValid = true;
        for (int i = 0; i < package.Frames.Count; i++)
        {
            VisualizerFrameSequenceFrameDescriptor? frame = package.Frames[i];
            string field = "frames[" + i.ToString(CultureInfo.InvariantCulture) + "]";
            if (frame is null)
            {
                Add(errors, "visualize.frame.required", field, "Frame descriptors cannot be null.");
                continue;
            }

            AddIf(errors, frame.FrameIndex != i, "visualize.frame.index", field + ".frameIndex", "Frame indices must be contiguous, zero-based, and ordered.");
            AddIf(errors, frame.PresentationTimestampTicks < 0, "visualize.frame.timestamp", field + ".presentationTimestampTicks", "Presentation timestamp cannot be negative.");
            AddIf(errors, frame.DurationTicks <= 0, "visualize.frame.duration", field + ".durationTicks", "Frame duration must be positive.");
            if (frame.PresentationTimestampTicks < previousEnd)
                intervalValid = false;
            try
            {
                previousEnd = checked(frame.PresentationTimestampTicks + frame.DurationTicks);
            }
            catch (OverflowException)
            {
                intervalValid = false;
            }
            AddIf(errors, frame.MediaType != VisualizerFrameSequencePackage.SvgMediaType,
                "visualize.frame.media_type", field + ".mediaType", "Only SVG frame bytes are accepted by this animatic contract.");
            AddIf(errors, frame.ByteLength <= 0, "visualize.frame.length", field + ".byteLength", "Frame byte length must be positive.");
            AddIf(errors, !IsSha256(frame.Sha256), "visualize.frame.digest.format", field + ".sha256", "Frame SHA-256 must be 64 lowercase hexadecimal characters.");

            if (frameBytes is not null && frameBytes.Count == package.Frames.Count)
            {
                byte[] bytes = frameBytes[i] ?? Array.Empty<byte>();
                AddIf(errors, bytes.LongLength != frame.ByteLength,
                    "visualize.frame.length_mismatch", field + ".byteLength", "Exact frame byte count does not match its descriptor.");
                if (IsSha256(frame.Sha256) && !FixedTimeEquals(Hash(bytes), frame.Sha256))
                    Add(errors, "visualize.frame.digest_mismatch", field + ".sha256", "Exact frame bytes do not match the declared SHA-256 digest.");
            }
        }

        AddIf(errors, !intervalValid, "visualize.frame.interval", "frames", "Frame presentation intervals must be ordered, non-overlapping, and representable.");

        if (frameBytes is not null && frameBytes.Count == package.Frames.Count &&
            package.UnsignedManifestBytes.Length > 0 && IsSha256(package.SequenceSha256) &&
            package.Frames.All(frame => frame is not null && IsSha256(frame.Sha256)))
        {
            string computed = ComputeSequenceDigest(package.UnsignedManifestBytes.ToArray(), frameBytes);
            AddIf(errors, !FixedTimeEquals(computed, package.SequenceSha256),
                "visualize.sequence.digest_mismatch", "sequenceSha256", "The sequence digest does not match the exact unsigned manifest bytes and ordered, length-framed SVG bytes.");
        }

        return errors.Count == 0 ? Array.Empty<PublicationValidationError>() : errors;
    }

    /// <summary>Computes the Visualize v1 sequence digest: manifest bytes followed by each little-endian Int32 length and exact frame bytes.</summary>
    public static string ComputeSequenceDigest(byte[] unsignedManifestBytes, IReadOnlyList<byte[]> frameBytes)
    {
        if (unsignedManifestBytes is null) throw new ArgumentNullException(nameof(unsignedManifestBytes));
        if (frameBytes is null) throw new ArgumentNullException(nameof(frameBytes));
        using (SHA256 hash = SHA256.Create())
        {
            hash.TransformBlock(unsignedManifestBytes, 0, unsignedManifestBytes.Length, unsignedManifestBytes, 0);
            foreach (byte[] frame in frameBytes)
            {
                if (frame is null) throw new ArgumentException("Frame bytes cannot contain null.", nameof(frameBytes));
                int length = frame.Length;
                byte[] prefix =
                {
                    (byte)(length & 0xff),
                    (byte)((length >> 8) & 0xff),
                    (byte)((length >> 16) & 0xff),
                    (byte)((length >> 24) & 0xff)
                };
                hash.TransformBlock(prefix, 0, prefix.Length, prefix, 0);
                hash.TransformBlock(frame, 0, frame.Length, frame, 0);
            }
            hash.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            return string.Concat(hash.Hash!.Select(value => value.ToString("x2", CultureInfo.InvariantCulture)));
        }
    }

    private static string Hash(byte[] bytes)
    {
        using (SHA256 hash = SHA256.Create())
            return string.Concat(hash.ComputeHash(bytes).Select(value => value.ToString("x2", CultureInfo.InvariantCulture)));
    }

    private static bool IsSha256(string? value) =>
        value is not null && value.Length == 64 &&
        value.All(character => character is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static bool FixedTimeEquals(string left, string right)
    {
        if (left.Length != right.Length) return false;
        int difference = 0;
        for (int i = 0; i < left.Length; i++) difference |= left[i] ^ right[i];
        return difference == 0;
    }

    private static void AddIf(List<PublicationValidationError> errors, bool condition, string code, string field, string message)
    {
        if (condition) Add(errors, code, field, message);
    }

    private static void Add(List<PublicationValidationError> errors, string code, string field, string message) =>
        errors.Add(new PublicationValidationError(code, field, message));
}