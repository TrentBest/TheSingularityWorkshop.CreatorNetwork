using System;
using System.Collections.Generic;
using System.Linq;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class PublicationValidatorTests
{
    [Fact]
    public void ValidManifestHasNoValidationErrors()
    {
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "pub:creator-123:channel-main",
            new CreatorIdentity("creator:123", "Ada"),
            "Research notes",
            "A portable channel.",
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[]
            {
                new ContentReference("content:one", "video/mp4", 1024, new string('a', 64), "https://example.test/video.mp4")
            });

        Assert.Empty(PublicationValidator.Validate(publication));
    }

    [Fact]
    public void DuplicateContentIdentitiesAreRejected()
    {
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:duplicate-content",
            new CreatorIdentity("creator:duplicate-content"),
            "Duplicate content",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[]
            {
                new ContentReference("content:same", "video/mp4", 10, new string('a', 64)),
                new ContentReference("content:same", "video/mp4", 20, new string('b', 64))
            });

        Assert.Contains(PublicationValidator.Validate(publication),
            error => error.Code == "content.id.duplicate");
        Assert.Contains(PublicationEvidenceValidator.Validate(publication),
            error => error.Code == "content.id.duplicate");
    }

    [Fact]
    public void UnsupportedSchemaIsActionable()
    {
        var publication = ValidPublication(schema: "creator-network.channel/99");

        var error = Assert.Single(PublicationValidator.Validate(publication));

        Assert.Equal("schema.unsupported", error.Code);
        Assert.Equal("schema", error.Field);
    }

    [Fact]
    public void MultipleInvalidFieldsAreReportedTogether()
    {
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "",
            new CreatorIdentity(""),
            "",
            null,
            "world",
            0,
            new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.FromHours(2)),
            new[] { new ContentReference("", "", -1, "not-a-digest") });

        IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);

        Assert.Contains(errors, x => x.Code == "publication.id.required");
        Assert.Contains(errors, x => x.Code == "creator.id.required");
        Assert.Contains(errors, x => x.Code == "visibility.invalid");
        Assert.Contains(errors, x => x.Code == "timestamp.not_utc");
        Assert.Contains(errors, x => x.Code == "content.sha256.invalid");
    }

    [Fact]
    public void NullManifestProducesOneErrorRatherThanThrowing()
    {
        var error = Assert.Single(PublicationValidator.Validate(null));

        Assert.Equal("publication.required", error.Code);
    }

    [Fact]
    public void ContentListIsSnapshottedAtConstruction()
    {
        var source = new List<ContentReference>
        {
            new("content:original", "video/mp4")
        };
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:snapshot",
            new CreatorIdentity("creator:snapshot"),
            "Snapshot",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            source);

        source.Add(new ContentReference("content:later", "video/mp4"));

        Assert.Single(publication.Content);
        Assert.Equal("content:original", publication.Content[0].Id);
    }

    [Fact]
    public void TypedExperienceArtifactReferenceAcceptsExactVersionDigestAndHttpLocation()
    {
        var reference = ContentReference.ForExperienceArtifact(
            42,
            "1.2.0",
            new string('b', 64),
            "https://repository.example/api/experiences/42/1.2.0/" + new string('b', 64),
            4096);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:experience-reference",
            new CreatorIdentity("creator:experience-reference"),
            "Experience reference",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Empty(PublicationValidator.Validate(publication));
    }

    [Fact]
    public void TypedExperienceArtifactReferenceRequiresVersionDigestAndOrigin()
    {
        var reference = new ContentReference(
            "experience:42",
            "application/vnd.singularityworkshop.experience-artifact+json",
            resourceKind: ContentReference.ExperienceArtifactResourceKind);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:incomplete-experience-reference",
            new CreatorIdentity("creator:experience-reference"),
            "Incomplete Experience reference",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);

        Assert.Contains(errors, x => x.Code == "content.version.required");
        Assert.Contains(errors, x => x.Code == "content.sha256.required");
        Assert.Contains(errors, x => x.Code == "content.source_uri.required");
    }

    [Fact]
    public void TypedArtifactReferenceRequiresOwningDomainNumericIdentity()
    {
        var reference = new ContentReference(
            "experience:42",
            ContentReference.ExperienceArtifactMediaType,
            4096,
            new string('b', 64),
            "https://repository.example/api/experiences/42/1.2.0/" + new string('b', 64),
            ContentReference.ExperienceArtifactResourceKind,
            "1.2.0");
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:invalid-artifact-id",
            new CreatorIdentity("creator:experience-reference"),
            "Invalid artifact ID",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Contains(PublicationValidator.Validate(publication),
            x => x.Code == "content.artifact_id.invalid");
    }


    [Fact]
    public void TypedMicroBundleArtifactUsesCanonicalPortableOntologyIdentity()
    {
        var reference = ContentReference.ForMicroBundleArtifact(
            "TheSingularityWorkshop.Renderer",
            "1.2.0",
            new string('c', 64),
            "https://repository.example/api/bundles/TheSingularityWorkshop.Renderer/1.2.0/" + new string('c', 64),
            8192);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:microbundle-reference",
            new CreatorIdentity("creator:microbundle-reference"),
            "MicroBundle reference",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Equal("TheSingularityWorkshop.Renderer", reference.Id);
        Assert.Empty(PublicationValidator.Validate(publication));
    }

    [Theory]
    [InlineData(" leading")]
    [InlineData("/leading")]
    [InlineData("trailing/")]
    [InlineData("double//segment")]
    [InlineData("bundle/../other")]
    [InlineData("bundle?query")]
    [InlineData("cafe\\u0301")]
    public void TypedMicroBundleArtifactRejectsNonCanonicalOntologyIdentity(string ontology)
    {
        var reference = new ContentReference(
            ontology,
            ContentReference.MicroBundleArtifactMediaType,
            8192,
            new string('c', 64),
            "https://repository.example/artifact",
            ContentReference.MicroBundleArtifactResourceKind,
            "1.2.0");
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:invalid-microbundle-reference",
            new CreatorIdentity("creator:microbundle-reference"),
            "Invalid MicroBundle reference",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Contains(PublicationValidator.Validate(publication),
            error => error.Code == "content.artifact_id.invalid");
    }


    [Theory]
    [InlineData(" 1.2.0")]
    [InlineData("1.2.0 ")]
    [InlineData("1.2.0 beta")]
    [InlineData("1:2.0")]
    [InlineData("1?2.0")]
    [InlineData("1#2.0")]
    [InlineData("1%2F0")]
    public void TypedMicroBundleArtifactRejectsVersionsOutsidePortableIdentityContract(string version)
    {
        var reference = new ContentReference(
            "TheSingularityWorkshop.Renderer",
            ContentReference.MicroBundleArtifactMediaType,
            8192,
            new string('c', 64),
            "https://repository.example/artifact",
            ContentReference.MicroBundleArtifactResourceKind,
            version);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:invalid-microbundle-version",
            new CreatorIdentity("creator:microbundle-reference"),
            "Invalid MicroBundle version",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Contains(PublicationValidator.Validate(publication),
            error => error.Code == "content.version.invalid");
    }

    [Fact]
    public void TypedExperienceArtifactKeepsItsOwningVersionCharacterRules()
    {
        var reference = ContentReference.ForExperienceArtifact(
            42,
            "1#2.0",
            new string('b', 64),
            "https://repository.example/api/experiences/42/1#2.0/" + new string('b', 64),
            4096);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:experience-version",
            new CreatorIdentity("creator:experience-reference"),
            "Experience reference",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Empty(PublicationValidator.Validate(publication));
    }

    [Fact]
    public void SourceUriRejectsNonHttpSchemesAndEmbeddedCredentials()
    {
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:unsafe-source",
            new CreatorIdentity("creator:unsafe-source"),
            "Unsafe source",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[]
            {
                new ContentReference("external:one", "application/octet-stream", sourceUri: "file:///etc/passwd"),
                new ContentReference("external:two", "application/octet-stream", sourceUri: "https://user:password@example.test/content")
            });

        IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);

        Assert.Equal(2, errors.Count(x => x.Code == "content.source_uri.invalid"));
    }


    [Fact]
    public void PublicationCarriesAndValidatesResourceScopedEvidence()
    {
        var source = new ContentReference("content:source", "application/octet-stream", 10, new string('a', 64));
        var alternative = new ContentReference("content:alternative", "image/svg+xml", 20, new string('b', 64));
        var sourceRights = new RightsDeclaration(
            "rights:source", source.Id, "rights-holder:creator",
            new[] { RightsAction.Display });
        var alternativeRights = new RightsDeclaration(
            "rights:alternative", alternative.Id, "rights-holder:creator",
            new[] { RightsAction.Display, RightsAction.Embed });
        var sourceProvenance = new ProvenanceRecord(
            "provenance:source", source.Id, "creator:123", "creator:123",
            "capture", DateTimeOffset.UtcNow,
            new[] { new ProvenanceReference(ProvenanceReferenceKind.DigitalWork, "work:one") },
            originatorStatus: ProvenanceOriginatorStatus.Claimed);
        var alternativeProvenance = new ProvenanceRecord(
            "provenance:alternative", alternative.Id, "creator:123", "creator:123",
            "approved-representation", DateTimeOffset.UtcNow,
            new[] { new ProvenanceReference(ProvenanceReferenceKind.ContentArtifact, source.Id) },
            originatorStatus: ProvenanceOriginatorStatus.Claimed);
        var offer = new RepresentationOffer(
            "offer:one", "creator:123", "work:one", source.Id, alternative.Id,
            "gallery.centerpiece", alternativeProvenance.RecordId, alternativeRights.DeclarationId);

        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema, "publication:evidence",
            new CreatorIdentity("creator:123"), "Evidence", null, "private", 1,
            DateTimeOffset.UtcNow, new[] { source, alternative }, null,
            new[] { sourceRights, alternativeRights },
            new[] { sourceProvenance, alternativeProvenance },
            new[] { offer });

        Assert.Empty(PublicationValidator.Validate(publication));
        Assert.Equal(2, publication.RightsDeclarations.Count);
        Assert.Equal(2, publication.ProvenanceRecords.Count);
        Assert.Single(publication.RepresentationOffers);
    }

    [Fact]
    public void PublicationEvidenceRejectsCrossWiredRightsAndMissingContent()
    {
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema, "publication:evidence-invalid",
            new CreatorIdentity("creator:123"), "Evidence", null, "private", 1,
            DateTimeOffset.UtcNow,
            new[] { new ContentReference("content:one", "application/octet-stream") },
            null,
            new[]
            {
                new RightsDeclaration("rights:wrong", "content:not-in-publication",
                    "rights-holder:creator", new[] { RightsAction.Display })
            });

        IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);

        Assert.Contains(errors, x => x.Code == "rights.resource.not_in_publication");
    }

    [Fact]
    public void LegacyPublicationWithoutEvidenceRemainsValid()
    {
        var publication = ValidPublication();

        Assert.Empty(PublicationValidator.Validate(publication));
        Assert.Empty(publication.RightsDeclarations);
        Assert.Empty(publication.ProvenanceRecords);
        Assert.Empty(publication.RepresentationOffers);
    }

    [Fact]
    public void EvidenceCollectionsAreSnapshottedAtConstruction()
    {
        var declarations = new List<RightsDeclaration>
        {
            new("rights:one", "content:one", "rights-holder:one", new[] { RightsAction.Display })
        };
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema, "publication:evidence-snapshot",
            new CreatorIdentity("creator:123"), "Evidence snapshot", null, "private", 1,
            DateTimeOffset.UtcNow,
            new[] { new ContentReference("content:one", "application/octet-stream") },
            rightsDeclarations: declarations);

        declarations.Add(new RightsDeclaration(
            "rights:two", "content:one", "rights-holder:one", new[] { RightsAction.Embed }));

        Assert.Single(publication.RightsDeclarations);
    }

    [Fact]
    public void EconomyCreatorShopCatalogReferencePreservesCanonicalShopIdentityAndOrigin()
    {
        Guid shopId = Guid.NewGuid();
        ContentReference reference = ContentReference.ForCreatorShopCatalog(
            shopId, "https://creator.example/shop/catalog");

        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:creator-shop",
            new CreatorIdentity("creator:shop-owner"),
            "Creator shop",
            "Optional discovery pointer to the creator's canonical Economy shop.",
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        Assert.Equal(shopId.ToString("D"), reference.Id);
        Assert.Equal(ContentReference.CreatorShopCatalogResourceKind, reference.ResourceKind);
        Assert.Equal(ContentReference.CreatorShopCatalogMediaType, reference.MediaType);
        Assert.Equal("https://creator.example/shop/catalog", reference.SourceUri);
        Assert.Null(reference.Version);
        Assert.Null(reference.Sha256);
        Assert.Empty(PublicationValidator.Validate(publication));
    }

    [Fact]
    public void EconomyCreatorShopCatalogReferenceRejectsMalformedIdentityTypeAndMissingOrigin()
    {
        var reference = new ContentReference(
            "not-a-guid",
            "application/json",
            resourceKind: ContentReference.CreatorShopCatalogResourceKind);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema,
            "publication:creator-shop-invalid",
            new CreatorIdentity("creator:shop-owner"),
            "Invalid creator shop",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow,
            new[] { reference });

        IReadOnlyList<PublicationValidationError> errors = PublicationValidator.Validate(publication);

        Assert.Contains(errors, error => error.Code == "content.creator_shop_id.invalid");
        Assert.Contains(errors, error => error.Code == "content.creator_shop_media_type.invalid");
        Assert.Contains(errors, error => error.Code == "content.creator_shop_origin.required");
    }

    [Fact]
    public void EconomyCreatorShopCatalogFactoryRejectsEmptyIdentityAndOrigin()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ContentReference.ForCreatorShopCatalog(Guid.Empty, "https://creator.example/shop"));
        Assert.Throws<ArgumentException>(() =>
            ContentReference.ForCreatorShopCatalog(Guid.NewGuid(), " "));
    }

    [Fact]
    public void EvidenceRecordIdentifiersMustBeUniqueWithinTheirOwnCollections()
    {
        var source = new ContentReference("content:source", "application/octet-stream");
        var alternativeOne = new ContentReference("content:alternative-one", "image/svg+xml");
        var alternativeTwo = new ContentReference("content:alternative-two", "image/svg+xml");
        var rightsOne = new RightsDeclaration(
            "rights:one", alternativeOne.Id, "rights-holder:creator",
            new[] { RightsAction.Display });
        var rightsTwo = new RightsDeclaration(
            "rights:two", alternativeTwo.Id, "rights-holder:creator",
            new[] { RightsAction.Display });
        var duplicateRights = new RightsDeclaration(
            "rights:one", alternativeTwo.Id, "rights-holder:creator",
            new[] { RightsAction.Embed });
        var provenanceOne = new ProvenanceRecord(
            "provenance:duplicate", alternativeOne.Id, "creator:one", null,
            "representation", DateTimeOffset.UtcNow,
            new[] { new ProvenanceReference(ProvenanceReferenceKind.ContentArtifact, source.Id) });
        var provenanceTwo = new ProvenanceRecord(
            "provenance:duplicate", alternativeTwo.Id, "creator:one", null,
            "representation", DateTimeOffset.UtcNow,
            new[] { new ProvenanceReference(ProvenanceReferenceKind.ContentArtifact, source.Id) });
        var offerOne = new RepresentationOffer(
            "offer:duplicate", "creator:one", "work:one", source.Id, alternativeOne.Id,
            "gallery.left", provenanceOne.RecordId, rightsOne.DeclarationId);
        var offerTwo = new RepresentationOffer(
            "offer:duplicate", "creator:one", "work:one", source.Id, alternativeTwo.Id,
            "gallery.right", provenanceTwo.RecordId, rightsTwo.DeclarationId);
        var publication = new ChannelPublication(
            ChannelPublication.CurrentSchema, "publication:duplicate-evidence",
            new CreatorIdentity("creator:one"), "Duplicate evidence", null, "private", 1,
            DateTimeOffset.UtcNow,
            new[] { source, alternativeOne, alternativeTwo },
            rightsDeclarations: new[] { rightsOne, rightsTwo, duplicateRights },
            provenanceRecords: new[] { provenanceOne, provenanceTwo },
            representationOffers: new[] { offerOne, offerTwo });

        IReadOnlyList<PublicationValidationError> errors = PublicationEvidenceValidator.Validate(publication);

        Assert.Contains(errors, error => error.Code == "rights.id.duplicate");
        Assert.Contains(errors, error => error.Code == "provenance.record_id.duplicate");
        Assert.Contains(errors, error => error.Code == "representation.offer_id.duplicate");
    }

    private static ChannelPublication ValidPublication(string? schema = null) =>
        new(
            schema ?? ChannelPublication.CurrentSchema,
            "pub:creator-123:channel-main",
            new CreatorIdentity("creator:123"),
            "Research notes",
            null,
            "public",
            1,
            DateTimeOffset.UtcNow);
}
