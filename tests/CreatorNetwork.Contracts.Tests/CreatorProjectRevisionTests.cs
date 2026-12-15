using System;
using System.Collections.Generic;
using System.Linq;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class CreatorProjectRevisionTests
{
    [Fact]
    public void ValidMultimodalProjectRevisionPreservesAssetsAndEditLineage()
    {
        var source = new ContentReference("asset:source", "image/png", 128, new string('a', 64));
        var output = new ContentReference("asset:render", "image/webp", 96, new string('b', 64));
        var operation = new CreatorEditOperation(
            "operation:one", "composite", "creator:one", DateTimeOffset.UtcNow,
            new[] { source.Id }, new[] { output.Id }, "workshop.visualize", "1.0");
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:poster", new CreatorIdentity("creator:one"),
            "Festival poster", 2, 1, DateTimeOffset.UtcNow,
            new[] { source, output }, new[] { operation });

        Assert.Empty(CreatorProjectRevisionValidator.Validate(revision));
        Assert.Equal("asset:source", revision.Operations[0].InputAssetIds[0]);
        Assert.Equal("asset:render", revision.Operations[0].OutputAssetIds[0]);
    }

    [Fact]
    public void ProjectRevisionSnapshotsCallerOwnedCollections()
    {
        var assets = new List<ContentReference> { new("asset:source", "text/markdown") };
        var inputs = new List<string> { "asset:source" };
        var operation = new CreatorEditOperation(
            "operation:one", "edit", "creator:one", DateTimeOffset.UtcNow,
            inputs, new[] { "asset:output" }, "workshop.hermit");
        var operations = new List<CreatorEditOperation> { operation };
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:notes", new CreatorIdentity("creator:one"),
            "Field notes", 1, null, DateTimeOffset.UtcNow, assets, operations);

        assets.Add(new ContentReference("asset:later", "text/plain"));
        inputs.Add("asset:later");
        operations.Clear();

        Assert.Single(revision.Assets);
        Assert.Single(revision.Operations);
        Assert.Single(revision.Operations[0].InputAssetIds);
    }

    [Fact]
    public void ValidatorRejectsInvalidRevisionAndDanglingEditLineage()
    {
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:broken", new CreatorIdentity("creator:one"),
            "Broken project", 1, 1, DateTimeOffset.UtcNow,
            new[] { new ContentReference("asset:source", "text/plain") },
            new[]
            {
                new CreatorEditOperation(
                    "operation:one", "edit", "creator:one", DateTimeOffset.UtcNow,
                    new[] { "asset:missing" }, new[] { "asset:source" }, "workshop.editor")
            });

        var errors = CreatorProjectRevisionValidator.Validate(revision);

        Assert.Contains(errors, x => x.Code == "project.parent_revision.invalid");
        Assert.Contains(errors, x => x.Code == "project.operation.input_missing");
    }

    [Fact]
    public void ValidatorRejectsDuplicateAssetsAndOperationIds()
    {
        var asset = new ContentReference("asset:duplicate", "text/plain");
        var operation = new CreatorEditOperation(
            "operation:duplicate", "edit", "creator:one", DateTimeOffset.UtcNow,
            new[] { asset.Id }, new[] { asset.Id }, "workshop.editor");
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:duplicates", new CreatorIdentity("creator:one"),
            "Duplicate identities", 1, null, DateTimeOffset.UtcNow,
            new[] { asset, asset }, new[] { operation, operation });

        var errors = CreatorProjectRevisionValidator.Validate(revision);

        Assert.Contains(errors, x => x.Code == "project.asset.duplicate");
        Assert.Contains(errors, x => x.Code == "project.operation.id_duplicate");
    }

    [Fact]
    public void ValidatorRequiresImmediateParentForEveryRevisionAfterTheInitialRevision()
    {
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:missing-parent", new CreatorIdentity("creator:one"),
            "Missing parent", 2, null, DateTimeOffset.UtcNow);

        var errors = CreatorProjectRevisionValidator.Validate(revision);

        Assert.Contains(errors, x => x.Code == "project.parent_revision.required");
    }

    [Fact]
    public void ValidatorRejectsNonAdjacentParentRevision()
    {
        var revision = new CreatorProjectRevision(
            CreatorProjectRevision.CurrentSchema, "project:skipped-parent", new CreatorIdentity("creator:one"),
            "Skipped parent", 4, 1, DateTimeOffset.UtcNow);

        var errors = CreatorProjectRevisionValidator.Validate(revision);

        Assert.Contains(errors, x => x.Code == "project.parent_revision.not_immediate");
    }

    [Fact]
    public void NullRevisionProducesActionableError()
    {
        var error = Assert.Single(CreatorProjectRevisionValidator.Validate(null));
        Assert.Equal("project.required", error.Code);
    }
}
