using System;
using System.Collections.Generic;
using System.Linq;

namespace CreatorNetwork.Contracts;

/// <summary>
/// Validates the evidence carried by one publication and its cross-record references.
/// This is structural consistency only; it does not verify identity, ownership, license, or authorization.
/// </summary>
public static class PublicationEvidenceValidator
{
    public static IReadOnlyList<PublicationValidationError> Validate(ChannelPublication publication)
    {
        if (publication is null)
            throw new ArgumentNullException(nameof(publication));
        var errors = new List<PublicationValidationError>();
        var contentIds = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < publication.Content.Count; i++)
        {
            ContentReference? item = publication.Content[i];
            if (item is null || string.IsNullOrWhiteSpace(item.Id))
                continue;

            if (!contentIds.Add(item.Id))
                errors.Add(new PublicationValidationError("content.id.duplicate",
                    $"content[{i}].id",
                    "Content identifiers must be unique within a publication."));
        }

        var rightsById = new Dictionary<string, RightsDeclaration>(StringComparer.Ordinal);
        for (int i = 0; i < publication.RightsDeclarations.Count; i++)
        {
            RightsDeclaration? declaration = publication.RightsDeclarations[i];
            string field = $"rightsDeclarations[{i}]";
            if (declaration is null)
            {
                errors.Add(new PublicationValidationError("rights.declaration.required", field,
                    "A rights declaration cannot be null."));
                continue;
            }

            errors.AddRange(RightsDeclarationValidator.Validate(declaration)
                .Select(error => Prefix(error, field)));
            if (rightsById.ContainsKey(declaration.DeclarationId))
                errors.Add(new PublicationValidationError("rights.id.duplicate", field + ".declarationId",
                    "Rights declaration identifiers must be unique within a publication."));
            else
                rightsById.Add(declaration.DeclarationId, declaration);
            if (!contentIds.Contains(declaration.ResourceId))
                errors.Add(new PublicationValidationError("rights.resource.not_in_publication",
                    field + ".resourceId",
                    "A publication rights declaration must reference a resource included in this publication."));
        }

        var provenanceById = new Dictionary<string, ProvenanceRecord>(StringComparer.Ordinal);
        errors.AddRange(ProvenanceGraphValidator.Validate(publication.ProvenanceRecords)
            .Select(error => Prefix(error, "provenanceRecords")));
        for (int i = 0; i < publication.ProvenanceRecords.Count; i++)
        {
            ProvenanceRecord? record = publication.ProvenanceRecords[i];
            if (record is null)
                continue;
            // ProvenanceGraphValidator already reports duplicate record IDs. Keep the first
            // record for deterministic offer resolution without emitting the same error twice.
            if (!provenanceById.ContainsKey(record.RecordId))
                provenanceById.Add(record.RecordId, record);
            if (!contentIds.Contains(record.OutputContentId))
                errors.Add(new PublicationValidationError("provenance.output.not_in_publication",
                    $"provenanceRecords[{i}].outputContentId",
                    "A provenance output must identify a content artifact included in this publication."));
        }

        var offerIds = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < publication.RepresentationOffers.Count; i++)
        {
            RepresentationOffer? offer = publication.RepresentationOffers[i];
            string field = $"representationOffers[{i}]";
            if (offer is null)
            {
                errors.Add(new PublicationValidationError("representation.offer.required", field,
                    "A representation offer cannot be null."));
                continue;
            }

            if (!offerIds.Add(offer.OfferId))
                errors.Add(new PublicationValidationError("representation.offer_id.duplicate",
                    field + ".offerId",
                    "Representation offer identifiers must be unique within a publication."));
            if (!contentIds.Contains(offer.SourceContentId))
                errors.Add(new PublicationValidationError("representation.source.not_in_publication",
                    field + ".sourceContentId",
                    "The offered source artifact must be included in this publication."));
            if (!contentIds.Contains(offer.AlternativeContentId))
                errors.Add(new PublicationValidationError("representation.alternative.not_in_publication",
                    field + ".alternativeContentId",
                    "The offered alternative artifact must be included in this publication."));

            provenanceById.TryGetValue(offer.ProvenanceRecordId, out ProvenanceRecord? provenance);
            rightsById.TryGetValue(offer.RightsDeclarationId, out RightsDeclaration? rights);
            errors.AddRange(RepresentationOfferValidator.Validate(offer, provenance, rights)
                .Select(error => Prefix(error, field)));
        }

        return errors;
    }

    private static PublicationValidationError Prefix(PublicationValidationError error, string prefix) =>
        new(error.Code, prefix + "." + error.Field, error.Message);
}
