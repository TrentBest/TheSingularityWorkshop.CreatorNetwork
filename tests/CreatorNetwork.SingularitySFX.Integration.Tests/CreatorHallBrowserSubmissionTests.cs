using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;
using Xunit;

namespace CreatorNetwork.SingularitySFX.Integration.Tests;

/// <summary>
/// Produces a real Visualize browser-v1 scene submission for the Creator Hall.
/// This is an authored scene fixture, not a live Experience capture or a live Renderer observer loop.
/// </summary>
public sealed class CreatorHallBrowserSubmissionTests
{
    [Fact]
    public void CreatorHallScene_ExportsAValidatedVisualizeBrowserSubmission()
    {
        var resources = new VisualizerResourceCatalog();
        var geometryId = new VisualizerResourceId(7001);
        resources.SetGeometry(geometryId, CreateBoxGeometry());

        var materials = new Dictionary<string, VisualizerResourceId>
        {
            ["stone"] = new(7101),
            ["wall"] = new(7102),
            ["trim"] = new(7103),
            ["glass"] = new(7104),
            ["floor"] = new(7105),
            ["cyan"] = new(7106),
            ["violet"] = new(7107),
            ["amber"] = new(7108),
            ["green"] = new(7109),
            ["dark"] = new(7110),
            ["wood"] = new(7111)
        };
        var colors = new Dictionary<string, Vector4>
        {
            ["stone"] = new(0.12f, 0.17f, 0.24f, 1f),
            ["wall"] = new(0.055f, 0.085f, 0.13f, 1f),
            ["trim"] = new(0.22f, 0.32f, 0.43f, 1f),
            ["glass"] = new(0.12f, 0.62f, 0.72f, 0.34f),
            ["floor"] = new(0.16f, 0.20f, 0.25f, 1f),
            ["cyan"] = new(0.08f, 0.82f, 0.82f, 1f),
            ["violet"] = new(0.48f, 0.30f, 0.86f, 1f),
            ["amber"] = new(0.92f, 0.56f, 0.18f, 1f),
            ["green"] = new(0.22f, 0.72f, 0.48f, 1f),
            ["dark"] = new(0.018f, 0.028f, 0.05f, 1f),
            ["wood"] = new(0.34f, 0.19f, 0.11f, 1f)
        };
        foreach (var (key, id) in materials)
            resources.SetMaterial(id, new VisualizerMaterial(1, colors[key], isDoubleSided: true));

        var objects = new List<VisualizerSceneObject>();
        ulong nextEntity = 8000;
        ulong nextPart = 9000;

        void Box(string material, float x, float y, float z, float width, float height, float depth, string label)
        {
            var entity = new VisualizerEntityId(++nextEntity);
            var transform = Matrix4x4.CreateScale(width, height, depth) *
                            Matrix4x4.CreateTranslation(x, y, z);
            var command = new VisualizerDrawCommand(
                geometryId, materials[material], transform, 36, 0, 0,
                VisualizerRepresentation.Near,
                entity: entity,
                partId: new VisualizerEntityPartId(++nextPart));
            objects.Add(new VisualizerSceneObject(entity, 0, true, [command]));
        }

        // Arrival plaza and the Creator Hall's unmistakable exterior.
        Box("stone", 0, -0.35f, 22, 46, 0.7f, 38, "arrival plaza");
        Box("floor", 0, -0.25f, -9, 27, 0.5f, 48, "hall floor");
        Box("wall", 0, 7.2f, -11, 27, 0.8f, 28, "hall roof");
        Box("wall", -13.1f, 3.6f, -11, 0.8f, 7.2f, 28, "left outer wall");
        Box("wall", 13.1f, 3.6f, -11, 0.8f, 7.2f, 28, "right outer wall");
        Box("wall", -8.1f, 3.6f, -25.2f, 10.8f, 7.2f, 0.8f, "rear wall left");
        Box("wall", 8.1f, 3.6f, -25.2f, 10.8f, 7.2f, 0.8f, "rear wall right");
        Box("wall", 0, 6.65f, -25.2f, 5.4f, 1.9f, 0.8f, "rear entry lintel");
        Box("trim", 0, 7.65f, 0, 28, 0.55f, 1.3f, "front crown");
        Box("trim", -12.3f, 3.6f, 0, 1.3f, 7.2f, 1.3f, "front left pier");
        Box("trim", 12.3f, 3.6f, 0, 1.3f, 7.2f, 1.3f, "front right pier");
        Box("wall", -11.1f, 3.5f, 0, 2.2f, 7f, 0.8f, "west facade pier");
        Box("wall", -3.1f, 3.5f, 0, 2.2f, 7f, 0.8f, "west inner facade pier");
        Box("wall", -7.1f, 6.4f, 0, 5.8f, 1.2f, 0.8f, "west facade crown");
        Box("wall", -7.1f, 0.5f, 0, 5.8f, 1f, 0.8f, "west facade sill");
        Box("wall", 11.1f, 3.5f, 0, 2.2f, 7f, 0.8f, "east facade pier");
        Box("wall", 3.1f, 3.5f, 0, 2.2f, 7f, 0.8f, "east inner facade pier");
        Box("wall", 7.1f, 6.4f, 0, 5.8f, 1.2f, 0.8f, "east facade crown");
        Box("wall", 7.1f, 0.5f, 0, 5.8f, 1f, 0.8f, "east facade sill");
        Box("trim", 0, 6.65f, 0, 4.2f, 1.7f, 0.9f, "entry lintel");
        Box("glass", -7.1f, 3.4f, 0.48f, 5.6f, 4.6f, 0.12f, "west display glazing");
        Box("glass", 7.1f, 3.4f, 0.48f, 5.6f, 4.6f, 0.12f, "east display glazing");
        Box("cyan", 0, 5.7f, 0.62f, 6.4f, 0.22f, 0.16f, "Creator Hall light band");
        Box("cyan", -2.1f, 3.4f, 0.62f, 0.12f, 6.8f, 0.2f, "entry left light");
        Box("cyan", 2.1f, 3.4f, 0.62f, 0.12f, 6.8f, 0.2f, "entry right light");

        // Atrium: central gathering island, wayfinding fins, and overhead structure.
        Box("trim", 0, 0.22f, -8, 7.5f, 0.35f, 5.2f, "atrium platform");
        Box("dark", 0, 1.2f, -8, 4.4f, 1.8f, 2.2f, "creator desk");
        Box("cyan", 0, 2.3f, -8, 3.6f, 0.12f, 1.7f, "creator desk display");
        Box("violet", -5.4f, 3.1f, -8, 0.22f, 5.6f, 0.3f, "west atrium fin");
        Box("cyan", 5.4f, 3.1f, -8, 0.22f, 5.6f, 0.3f, "east atrium fin");
        for (int i = 0; i < 6; i++)
            Box(i % 2 == 0 ? "cyan" : "violet", -8.5f + i * 3.4f, 6.65f, -3.5f, 0.12f, 0.12f, 18f, "ceiling light rail");

        // Two side wings, each with two real openings in the side wall.
        foreach (float x in new[] { -13.1f, 13.1f })
        {
            Box("wall", x, 3.6f, -2.7f, 0.8f, 7.2f, 5.4f, "side wall front segment");
            Box("wall", x, 3.6f, -12f, 0.8f, 7.2f, 6.8f, "side wall middle segment");
            Box("wall", x, 3.6f, -21.8f, 0.8f, 7.2f, 6.4f, "side wall rear segment");
        }
        // Studio thresholds are open: frames sit at the wall plane, not over a blocked wall.
        Portal(-12.7f, -7f, "cyan", side: true);
        Portal(-12.7f, -17f, "violet", side: true);
        Portal(12.7f, -7f, "amber", side: true);
        Portal(12.7f, -17f, "green", side: true);
        Portal(0, -24.7f, "cyan", side: false);

        // Studio wing floors, work surfaces, and distinct visual anchors.
        Wing(-19f, -7f, "cyan", "Visual Arts & Design", 1);
        Wing(-19f, -17f, "violet", "Music & Performance", 2);
        Wing(19f, -7f, "amber", "Film, Video & Storytelling", 3);
        Wing(19f, -17f, "green", "Crafts, Trades & Making", 4);
        Box("floor", 0, -0.05f, -31f, 17f, 0.3f, 10f, "games studio floor");
        Box("wall", -8.3f, 3.2f, -31f, 0.5f, 6.4f, 10f, "games studio left");
        Box("wall", 8.3f, 3.2f, -31f, 0.5f, 6.4f, 10f, "games studio right");
        Box("wall", 0, 3.2f, -36f, 17f, 6.4f, 0.5f, "games studio rear");
        Box("cyan", 0, 3.2f, -34.4f, 8f, 0.16f, 0.18f, "games studio feature");
        Box("dark", 0, 1.1f, -31f, 6f, 1.5f, 2.4f, "games experience table");
        Box("violet", 0, 2.1f, -31f, 5f, 0.12f, 1.7f, "games experience display");

        // Exterior landscaping and illuminated wayfinding.
        for (int i = 0; i < 8; i++)
        {
            float x = -17.5f + i * 5f;
            Box("trim", x, 0.35f, 13f, 0.18f, 0.7f, 0.18f, "plaza bollard");
            Box("cyan", x, 0.78f, 13f, 0.3f, 0.12f, 0.3f, "plaza bollard light");
        }

        var scene = new VisualizerSceneSnapshot("creator-hall-arrival", 1, objects);
        var observerPosition = new Vector3(0, 1.7f, 22f);
        var target = new Vector3(0, 1.7f, 0);
        var view = new VisualizerView(
            observerPosition,
            Matrix4x4.CreateLookAt(observerPosition, target, Vector3.UnitY),
            Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 3f, 16f / 9f, 0.1f, 180f));
        var frame = scene.CreateFrame(view);
        var json = VisualizerFrameSubmissionExporter.Export(
            frame,
            resources,
            new VisualizerFrameProvenance(
                "creator-hall-arrival", 1, "creator-hall-arrival:1",
                "creator-hall-visitor", 1,
                "creator-hall.local-right-handed", "meters"));

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.Equal("visualize.browser-submission.v1", root.GetProperty("schema").GetString());
        Assert.Equal("creator-hall-arrival", root.GetProperty("source").GetProperty("sourceId").GetString());
        Assert.True(root.GetProperty("commands").GetArrayLength() >= 50);
        Assert.Equal(objects.Count, root.GetProperty("commands").GetArrayLength());

        string? outputDirectory = Environment.GetEnvironmentVariable("CREATORNETWORK_CREATOR_HALL_PATH");
        if (!string.IsNullOrWhiteSpace(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
            File.WriteAllText(Path.Combine(outputDirectory, "submission.json"), json);
            var evidence = new
            {
                schema = "creatornetwork.creator-hall-scene.v1",
                creatorNetworkSourceRevision = Environment.GetEnvironmentVariable("CREATORNETWORK_SOURCE_REVISION"),
                visualizeSourceRevision = Environment.GetEnvironmentVariable("VISUALIZE_SOURCE_REVISION"),
                sceneId = scene.SceneIdentity,
                sceneRevision = scene.Revision,
                coordinateFrame = "creator-hall.local-right-handed",
                spatialUnit = "meters",
                authoredSceneFixture = true,
                liveExperienceCapture = false,
                liveRendererObserverLoop = false,
                commandCount = root.GetProperty("commands").GetArrayLength(),
                entityCount = root.GetProperty("commands").GetArrayLength(),
                submissionSha256 = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(json))).ToLowerInvariant()
            };
            File.WriteAllText(
                Path.Combine(outputDirectory, "scene.json"),
                JsonSerializer.Serialize(evidence, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        }

        void Portal(float x, float z, string accent, bool side)
        {
            if (side)
            {
                Box(accent, x, 3.4f, z - 1.6f, 0.22f, 6.8f, 0.22f, "portal jamb");
                Box(accent, x, 3.4f, z + 1.6f, 0.22f, 6.8f, 0.22f, "portal jamb");
                Box(accent, x, 6.7f, z, 0.22f, 0.25f, 3.4f, "portal header");
            }
            else
            {
                Box(accent, -2.1f, 3.4f, z, 0.22f, 6.8f, 0.22f, "portal jamb");
                Box(accent, 2.1f, 3.4f, z, 0.22f, 6.8f, 0.22f, "portal jamb");
                Box(accent, 0, 6.7f, z, 4.4f, 0.25f, 0.22f, "portal header");
            }
        }

        void Wing(float x, float z, string accent, string title, int number)
        {
            float direction = x < 0 ? -1 : 1;
            Box("floor", x, -0.05f, z, 12f, 0.3f, 8f, title + " floor");
            Box("wall", x + direction * 6f, 3.2f, z, 0.5f, 6.4f, 8f, title + " outer wall");
            Box("wall", x, 3.2f, z - 4f, 12f, 6.4f, 0.5f, title + " rear wall");
            Box(accent, x, 4.7f, z - 3.72f, 7f, 0.16f, 0.18f, title + " sign");
            Box("dark", x, 1f, z, 5f, 1.2f, 2.2f, title + " work table");
            Box(accent, x, 1.72f, z, 4.4f, 0.12f, 1.8f, title + " work surface");
            Box("wood", x + direction * 2.8f, 1.3f, z - 1.5f, 1.4f, 2.4f, 1.2f, title + " equipment");
            Box("trim", x - direction * 2.7f, 1.2f, z + 1.4f, 1.5f, 2.2f, 1.5f, title + " display");
            Box("cyan", x, 5.5f, z + 3.2f, 4f, 0.12f, 0.18f, title + " overhead light");
        }
    }

    private static VisualizerGeometry CreateBoxGeometry()
    {
        var vertices = new[]
        {
            new VisualizerVertex(new Vector3(-0.5f, -0.5f, -0.5f), Vector3.UnitY, Vector2.Zero, Vector4.One),
            new VisualizerVertex(new Vector3( 0.5f, -0.5f, -0.5f), Vector3.UnitY, Vector2.UnitX, Vector4.One),
            new VisualizerVertex(new Vector3( 0.5f,  0.5f, -0.5f), Vector3.UnitY, Vector2.One, Vector4.One),
            new VisualizerVertex(new Vector3(-0.5f,  0.5f, -0.5f), Vector3.UnitY, Vector2.UnitY, Vector4.One),
            new VisualizerVertex(new Vector3(-0.5f, -0.5f,  0.5f), Vector3.UnitY, Vector2.Zero, Vector4.One),
            new VisualizerVertex(new Vector3( 0.5f, -0.5f,  0.5f), Vector3.UnitY, Vector2.UnitX, Vector4.One),
            new VisualizerVertex(new Vector3( 0.5f,  0.5f,  0.5f), Vector3.UnitY, Vector2.One, Vector4.One),
            new VisualizerVertex(new Vector3(-0.5f,  0.5f,  0.5f), Vector3.UnitY, Vector2.UnitY, Vector4.One)
        };
        uint[] indices =
        [
            0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7,
            0, 1, 5, 0, 5, 4, 2, 3, 7, 2, 7, 6,
            0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5
        ];
        return new VisualizerGeometry(1, vertices, indices);
    }
}
