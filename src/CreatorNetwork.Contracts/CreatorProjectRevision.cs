using System;
using System.Collections.Generic;

namespace CreatorNetwork.Contracts;

/// <summary>
/// An immutable, modality-neutral snapshot of an editable creator project.
/// It records source/finalized assets and the declared edit lineage; it does not
/// execute editing operations or contain media bytes.
/// </summary>
public sealed class CreatorProjectRevision
{
    /// <summary>Schema identifier for the first creator-project revision contract.</summary>
    public const string CurrentSchema = "creator-network.project-revision/1";

    /// <summary>Creates an immutable project revision. Validate untrusted instances before accepting them.</summary>
    public CreatorProjectRevision(
        string schema,
        string projectId,
        CreatorIdentity creator,
        string title,
        long revision,
        long? parentRevision,
        DateTimeOffset updatedAt,
        IReadOnlyList<ContentReference>? assets = null,
        IReadOnlyList<CreatorEditOperation>? operations = null)
    {
        Schema = schema ?? string.Empty;
        ProjectId = projectId ?? string.Empty;
        Creator = creator ?? throw new ArgumentNullException(nameof(creator));
        Title = title ?? string.Empty;
        Revision = revision;
        ParentRevision = parentRevision;
        UpdatedAt = updatedAt;
        Assets = Snapshot(assets);
        Operations = Snapshot(operations);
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

    /// <summary>Versioned project-revision schema identifier.</summary>
    public string Schema { get; }
    /// <summary>Stable logical project identity across revisions and providers.</summary>
    public string ProjectId { get; }
    /// <summary>Creator identity assertion associated with this revision.</summary>
    public CreatorIdentity Creator { get; }
    /// <summary>Human-readable project title.</summary>
    public string Title { get; }
    /// <summary>Positive, monotonically increasing revision number within this project.</summary>
    public long Revision { get; }
    /// <summary>Immediate parent revision, or null for the initial revision.</summary>
    public long? ParentRevision { get; }
    /// <summary>UTC timestamp of this project snapshot.</summary>
    public DateTimeOffset UpdatedAt { get; }
    /// <summary>Source, intermediate, and finalized assets referenced by this snapshot.</summary>
    public IReadOnlyList<ContentReference> Assets { get; }
    /// <summary>Declared edit/derivation operations in project order.</summary>
    public IReadOnlyList<CreatorEditOperation> Operations { get; }
}

/// <summary>
/// An immutable declaration that a tool transformed one or more referenced assets
/// into one or more output assets. It records lineage; it does not prove the tool ran.
/// </summary>
public sealed class CreatorEditOperation
{
    /// <summary>Creates an edit-operation lineage record.</summary>
    public CreatorEditOperation(
        string operationId,
        string operation,
        string actorId,
        DateTimeOffset occurredAt,
        IReadOnlyList<string>? inputAssetIds,
        IReadOnlyList<string>? outputAssetIds,
        string toolId,
        string? toolVersion = null)
    {
        OperationId = operationId ?? string.Empty;
        Operation = operation ?? string.Empty;
        ActorId = actorId ?? string.Empty;
        OccurredAt = occurredAt;
        InputAssetIds = Snapshot(inputAssetIds);
        OutputAssetIds = Snapshot(outputAssetIds);
        ToolId = toolId ?? string.Empty;
        ToolVersion = toolVersion;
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

    /// <summary>Stable identity of this operation within the project lineage.</summary>
    public string OperationId { get; }
    /// <summary>Operation kind, such as edit, composite, render, transcode, or annotate.</summary>
    public string Operation { get; }
    /// <summary>Actor assertion for the operation; verification belongs to the trusted host.</summary>
    public string ActorId { get; }
    /// <summary>UTC time at which the operation is asserted to have occurred.</summary>
    public DateTimeOffset OccurredAt { get; }
    /// <summary>Exact asset identities consumed by the operation.</summary>
    public IReadOnlyList<string> InputAssetIds { get; }
    /// <summary>Exact asset identities produced by the operation.</summary>
    public IReadOnlyList<string> OutputAssetIds { get; }
    /// <summary>Stable identity of the first-party or external tool that performed the operation.</summary>
    public string ToolId { get; }
    /// <summary>Optional exact tool version; omit only when unavailable.</summary>
    public string? ToolVersion { get; }
}
