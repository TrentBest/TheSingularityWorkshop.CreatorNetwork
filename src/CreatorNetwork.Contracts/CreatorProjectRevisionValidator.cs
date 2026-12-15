using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CreatorNetwork.Contracts;

/// <summary>Validates immutable creator-project revision snapshots and their declared edit lineage.</summary>
public static class CreatorProjectRevisionValidator
{
    /// <summary>Validates a project revision. An empty result means structurally valid, not trusted or executable.</summary>
    public static IReadOnlyList<PublicationValidationError> Validate(CreatorProjectRevision? revision)
    {
        if (revision is null)
            return new[] { new PublicationValidationError("project.required", "$", "A project revision is required.") };

        var errors = new List<PublicationValidationError>();
        if (!string.Equals(revision.Schema, CreatorProjectRevision.CurrentSchema, StringComparison.Ordinal))
            Add(errors, "project.schema.unsupported", "schema", "Unsupported creator project revision schema.");
        if (string.IsNullOrWhiteSpace(revision.ProjectId))
            Add(errors, "project.id.required", "projectId", "Provide a stable logical project identifier.");
        if (string.IsNullOrWhiteSpace(revision.Creator.Id))
            Add(errors, "project.creator.required", "creator.id", "Provide a creator identity assertion.");
        if (string.IsNullOrWhiteSpace(revision.Title))
            Add(errors, "project.title.required", "title", "Provide a project title.");
        if (revision.Revision <= 0)
            Add(errors, "project.revision.invalid", "revision", "Project revision must be positive.");
        if (revision.Revision == 1 && revision.ParentRevision.HasValue)
            Add(errors, "project.parent_revision.invalid", "parentRevision", "The initial project revision cannot have a parent.");
        else if (revision.Revision > 1 && !revision.ParentRevision.HasValue)
            Add(errors, "project.parent_revision.required", "parentRevision", "Every revision after the initial revision must identify its immediate parent.");
        else if (revision.ParentRevision.HasValue &&
                 revision.ParentRevision.Value != revision.Revision - 1)
            Add(errors, "project.parent_revision.not_immediate", "parentRevision", "A project revision must identify the immediately preceding revision as its parent.");
        if (revision.UpdatedAt.Offset != TimeSpan.Zero)
            Add(errors, "project.timestamp.not_utc", "updatedAt", "Project revision timestamp must be UTC.");

        var assets = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < revision.Assets.Count; i++)
        {
            ContentReference? asset = revision.Assets[i];
            string field = "assets[" + i.ToString(CultureInfo.InvariantCulture) + "]";
            if (asset is null)
            {
                Add(errors, "project.asset.required", field, "Project assets cannot contain null references.");
                continue;
            }
            if (string.IsNullOrWhiteSpace(asset.Id))
                Add(errors, "project.asset.id.required", field + ".id", "Provide an exact asset identifier.");
            else if (!assets.Add(asset.Id))
                Add(errors, "project.asset.duplicate", field + ".id", "Asset identifiers must be unique within a project revision.");
        }

        var operationIds = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < revision.Operations.Count; i++)
        {
            CreatorEditOperation? operation = revision.Operations[i];
            string field = "operations[" + i.ToString(CultureInfo.InvariantCulture) + "]";
            if (operation is null)
            {
                Add(errors, "project.operation.required", field, "Project operations cannot contain null records.");
                continue;
            }
            if (string.IsNullOrWhiteSpace(operation.OperationId))
                Add(errors, "project.operation.id.required", field + ".operationId", "Provide a stable operation identifier.");
            else if (!operationIds.Add(operation.OperationId))
                Add(errors, "project.operation.id_duplicate", field + ".operationId", "Operation identifiers must be unique within a project revision.");
            if (string.IsNullOrWhiteSpace(operation.Operation))
                Add(errors, "project.operation.kind.required", field + ".operation", "Provide an operation kind.");
            if (string.IsNullOrWhiteSpace(operation.ActorId))
                Add(errors, "project.operation.actor.required", field + ".actorId", "Provide the asserted actor identity.");
            if (string.IsNullOrWhiteSpace(operation.ToolId))
                Add(errors, "project.operation.tool.required", field + ".toolId", "Provide the tool capability identity.");
            if (operation.OccurredAt.Offset != TimeSpan.Zero)
                Add(errors, "project.operation.timestamp.not_utc", field + ".occurredAt", "Operation timestamp must be UTC.");
            if (operation.OutputAssetIds.Count == 0)
                Add(errors, "project.operation.output.required", field + ".outputAssetIds", "Each operation must declare at least one output asset.");

            ValidateReferences(operation.InputAssetIds, assets, errors, field + ".inputAssetIds", "project.operation.input_missing");
            ValidateReferences(operation.OutputAssetIds, assets, errors, field + ".outputAssetIds", "project.operation.output_missing");
        }

        return errors.Count == 0 ? Array.Empty<PublicationValidationError>() : errors;
    }

    private static void ValidateReferences(
        IReadOnlyList<string> references,
        HashSet<string> assets,
        List<PublicationValidationError> errors,
        string field,
        string missingCode)
    {
        for (int i = 0; i < references.Count; i++)
        {
            string id = references[i] ?? string.Empty;
            if (string.IsNullOrWhiteSpace(id) || !assets.Contains(id))
                Add(errors, missingCode, field + "[" + i.ToString(CultureInfo.InvariantCulture) + "]",
                    "Edit lineage must reference an asset included in this immutable project revision.");
        }
    }

    private static void Add(List<PublicationValidationError> errors, string code, string field, string message) =>
        errors.Add(new PublicationValidationError(code, field, message));
}
