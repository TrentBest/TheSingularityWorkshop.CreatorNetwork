using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class VisualizerFrameSequencePackageValidatorTests
{
    [Fact]
    public void ValidatesExactOrderedFramesAndProducerSequenceDigest()
    {
        byte[] manifest = Encoding.UTF8.GetBytes("{\"schema\":\"visualize.frame-sequence.v1\",\"sequenceId\":\"lap-1\"}");
        byte[][] frames = { Encoding.UTF8.GetBytes("<svg>frame zero</svg>"), Encoding.UTF8.GetBytes("<svg>frame one</svg>") };
        var package = CreatePackage(manifest, frames);

        Assert.Empty(VisualizerFrameSequencePackageValidator.Validate(package, frames));
    }

    [Fact]
    public void RejectsTamperedFrameEvenWhenDescriptorStillClaimsOriginalDigest()
    {
        byte[] manifest = Encoding.UTF8.GetBytes("{\"schema\":\"visualize.frame-sequence.v1\"}");
        byte[][] frames = { Encoding.UTF8.GetBytes("<svg>original</svg>") };
        var package = CreatePackage(manifest, frames);
        byte[][] tampered = { Encoding.UTF8.GetBytes("<svg>tampered</svg>") };

        var errors = VisualizerFrameSequencePackageValidator.Validate(package, tampered);

        Assert.Contains(errors, error => error.Code == "visualize.frame.digest_mismatch");
        Assert.Contains(errors, error => error.Code == "visualize.sequence.digest_mismatch");
    }

    [Fact]
    public void RejectsOverlappingIntervalsAndNonContiguousIndices()
    {
        byte[] manifest = Encoding.UTF8.GetBytes("{}");
        byte[][] frames = { Encoding.UTF8.GetBytes("<svg>a</svg>"), Encoding.UTF8.GetBytes("<svg>b</svg>") };
        var package = CreatePackage(manifest, frames, overlapping: true);

        var errors = VisualizerFrameSequencePackageValidator.Validate(package, frames);

        Assert.Contains(errors, error => error.Code == "visualize.frame.index");
        Assert.Contains(errors, error => error.Code == "visualize.frame.interval");
    }

    [Fact]
    public void RejectsEncodedVideoRepresentationAtAnimaticBoundary()
    {
        byte[] manifest = Encoding.UTF8.GetBytes("{}");
        byte[][] frames = { Encoding.UTF8.GetBytes("<svg>a</svg>") };
        var package = CreatePackage(manifest, frames, representation: "video/mp4");

        var errors = VisualizerFrameSequencePackageValidator.Validate(package, frames);

        Assert.Contains(errors, error => error.Code == "visualize.representation.unsupported");
    }

    [Fact]
    public void PackageSnapshotsManifestAndFrameDescriptors()
    {
        byte[] manifest = Encoding.UTF8.GetBytes("{}");
        byte[][] frames = { Encoding.UTF8.GetBytes("<svg>a</svg>") };
        var descriptor = Descriptor(0, 0, 1, frames[0]);
        var descriptors = new List<VisualizerFrameSequenceFrameDescriptor> { descriptor };
        var package = new VisualizerFrameSequencePackage(
            VisualizerFrameSequencePackage.CurrentSchema,
            VisualizerFrameSequencePackage.VisualizeManifestSchema,
            "lap-1", VisualizerFrameSequencePackage.AnimaticRepresentation, 800, 600,
            "scene-1", "session-1", "experience-rev-1", "renderer-rev-1",
            "cpu-svg", "svg", descriptors, manifest,
            VisualizerFrameSequencePackageValidator.ComputeSequenceDigest(manifest, frames));

        descriptors.Clear();
        manifest[0] = 0;

        Assert.Single(package.Frames);
        Assert.NotEqual(manifest, package.UnsignedManifestBytes.ToArray());
    }

    private static VisualizerFrameSequencePackage CreatePackage(
        byte[] manifest, byte[][] frames, bool overlapping = false, string? representation = null)
    {
        VisualizerFrameSequenceFrameDescriptor[] descriptors = frames.Length > 1
            ? new[]
            {
                Descriptor(overlapping ? 2 : 0, 0, 10, frames[0]),
                Descriptor(1, overlapping ? 5 : 10, 10, frames[1])
            }
            : new[] { Descriptor(0, 0, 10, frames[0]) };
        return new VisualizerFrameSequencePackage(
            VisualizerFrameSequencePackage.CurrentSchema,
            VisualizerFrameSequencePackage.VisualizeManifestSchema,
            "lap-1", representation ?? VisualizerFrameSequencePackage.AnimaticRepresentation, 800, 600,
            "scene-1", "session-1", "experience-rev-1", "renderer-rev-1",
            "cpu-svg", "svg", descriptors, manifest,
            VisualizerFrameSequencePackageValidator.ComputeSequenceDigest(manifest, frames));
    }

    private static VisualizerFrameSequenceFrameDescriptor Descriptor(int index, long timestamp, long duration, byte[] bytes) =>
        new(index, timestamp, duration, VisualizerFrameSequencePackage.SvgMediaType,
            bytes.Length, Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
}