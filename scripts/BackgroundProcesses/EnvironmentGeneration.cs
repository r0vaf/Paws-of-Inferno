// Puzzle spawn directions, measured clockwise from north.
// All 24 positions are the rougly equal distance from (0, 0).
//
// 12 / N     0°
// NNE       22.5°
// 1         30°
// NE        45°
// 2         60°
// ENE       67.5°
// 3 / E     90°
// ESE      112.5°
// 4        120°
// SE       135°
// 5        150°
// SSE      157.5°
// 6 / S    180°
// SSW      202.5°
// 7        210°
// SW       225°
// 8        240°
// WSW      247.5°
// 9 / W    270°
// WNW      292.5°
// 10       300°
// NW       315°
// 11       330°
// NNW      337.5°

namespace PawsofInferno.scripts;

using System;
using Godot;



public partial class EnvironmentGeneration : Node2D
{
    
    [ExportGroup("PlaySettings")]
    [Export] private float playAreaRadius = 8192f; // 2^13
    [Export] private int puzzleSpawnCount = 4; // Number of puzzle spawn positions around the player
    [Export] private float puzzlePlayAreaRadius = 512f; // 2^9
    [Export] private float puzzleMinSpawnRadius = 2048f; // 2^11
    [Export] private float puzzleMaxSpawnRadius = 4096f; // 2^12

    [ExportGroup("EnvironmentSettings")]
    [Export] private float density = 1f; // Density for environment elements
    [Export] private float bushWeight = 1f; // Weight for bush spawning in the environment
    [Export] private float pillarWeight = 1f; // Weight for pillar spawning in the environment

    [ExportGroup("Imports")]
    [Export] private PackedScene[] puzzleScenes;
    [Export] private PackedScene[] bushScenes;
    [Export] private PackedScene[] pillarScenes;
    [Export] private PackedScene _keyScene;
    [Export] private Door _door;


    private Vector2[] puzzleSpawnPositions;


    public override void _Ready()
    {
        CreatePlayAreaBackground();
        InitializePuzzleMusic();
        ChoosePuzzleSpawnPositions();
        GeneratePuzzles();
        GenerateEnvironment();
    }

    private void ChoosePuzzleSpawnPositions()
    {
        // Determine unique puzzle spawn positions around the player based on predefined angles and random radii
        float[] angles = {0f, 22.5f, 30f, 45f, 60f, 67.5f, 90f, 112.5f, 120f, 135f, 150f, 157.5f, 180f, 202.5f, 210f, 225f, 240f, 247.5f, 270f, 292.5f, 300f, 315f, 330f, 337.5f};
        Random random = new Random();

        // Throw error if there's more than 24 unique positions requested
        if (puzzleSpawnCount > angles.Length)
        {
            throw new ArgumentException("Cannot request more unique puzzle spawn positions than available angles.");
        }

        int[] locationIndexes = new int[puzzleSpawnCount];

        for (int i = 0; i < puzzleSpawnCount; i++)
        {
            locationIndexes[i] = random.Next(angles.Length);
            
            // Check to ensure the chosen location index is unique
            for (int j = 0; j < i; j++)
            {
                if (locationIndexes[i] == locationIndexes[j])
                {
                    i--; // Retry this iteration
                    break;
                }
            }
        }

        // Generate the actual puzzle spawn positions based on the chosen angles and radii
        puzzleSpawnPositions = new Vector2[puzzleSpawnCount];
        for (int i = 0; i < puzzleSpawnCount; i++)
        {
            float angle = Mathf.DegToRad(angles[locationIndexes[i]]);
            float radius = Mathf.Lerp(puzzleMinSpawnRadius, puzzleMaxSpawnRadius, (float)random.NextDouble());
            puzzleSpawnPositions[i] = Vector2.Up.Rotated(angle) * radius;

            GD.Print($"Puzzle spawn position {i}: {puzzleSpawnPositions[i]}");
        }
    }

    private void GeneratePuzzles()
    {
        for (int i = 0; i < puzzleSpawnCount; i++)
        {
            if (puzzleScenes.Length == 0)
                continue;

            PackedScene puzzleScene = puzzleScenes[Random.Shared.Next(puzzleScenes.Length)];
            var puzzleInstance = puzzleScene.Instantiate<RewardPuzzle>();

            puzzleInstance.Position = puzzleSpawnPositions[i];
            puzzleInstance.Completed += SpawnKey;
            puzzleInstance.Completed += OnPuzzleCompletedMusic;
            _musicPuzzleCount++;

            AddChild(puzzleInstance);
            GeneratePuzzleArrow(puzzleSpawnPositions[i]);
            GD.Print($"Generated puzzle instance at position {puzzleSpawnPositions[i]}");
        }
    }

    private void SpawnKey(Vector2 worldPosition)
    {
        var key = _keyScene.Instantiate<KeyPickup>();
        key.Position = ToLocal(worldPosition);

        // Count the key when the player picks it up.
        key.Collected += _door.OnKeyCollected;

        // The puzzle can complete during a physics callback.
        CallDeferred(Node.MethodName.AddChild, key);
    }

    private void GenerateEnvironment()
    {
        // Remove empty Inspector slots so every scene we pick can be instantiated.
        var bushes = Array.FindAll(
            bushScenes ?? Array.Empty<PackedScene>(), scene => scene != null);
        var pillars = Array.FindAll(
            pillarScenes ?? Array.Empty<PackedScene>(), scene => scene != null);

        // A prop type can only be selected if it has scenes and a positive weight.
        float bushChanceWeight = bushes.Length > 0 ? Mathf.Max(0f, bushWeight) : 0f;
        float pillarChanceWeight = pillars.Length > 0 ? Mathf.Max(0f, pillarWeight) : 0f;
        float totalWeight = bushChanceWeight + pillarChanceWeight;

        if (density <= 0f || playAreaRadius <= 0f || totalWeight <= 0f)
            return;

        // At density 1, target one prop per 512 × 512 units of arena area.
        const float areaPerProp = 512f * 512f;
        int propCount = Mathf.RoundToInt(
            Mathf.Pi * playAreaRadius * playAreaRadius / areaPerProp * density);

        // Leave twice as much room around the player start as around each puzzle.
        float originClearance = puzzlePlayAreaRadius;
        var random = Random.Shared;

        for (int i = 0; i < propCount; i++)
        {
            // Use the weights to pick bushes or pillars, then pick a scene from that type.
            var scenes = random.NextDouble() * totalWeight < bushChanceWeight
                ? bushes
                : pillars;

            var sprite = scenes[random.Next(scenes.Length)].Instantiate<Sprite2D>();

            // Read the scene's frame grid so sheets with different frame counts work.
            sprite.Frame = random.Next(sprite.Hframes * sprite.Vframes);

            // Half the scaled diagonal gives us a circle that covers the centered sprite.
            float propRadius = (sprite.GetRect().Size * sprite.Scale).Length() * 0.5f;
            float puzzleClearance = puzzlePlayAreaRadius + propRadius;
            bool placed = false;

            // Limit retries in case there isn't enough room for every prop.
            for (int attempt = 0; attempt < 16; attempt++)
            {
                // Use the square root so positions spread evenly by area across the circle.
                float angle = (float)random.NextDouble() * Mathf.Tau;
                float radius = Mathf.Sqrt((float)random.NextDouble()) * playAreaRadius;
                Vector2 position = Vector2.Up.Rotated(angle) * radius;

                // Keep the entire prop away from the start and inside the arena.
                if (radius < originClearance + propRadius ||
                    radius + propRadius > playAreaRadius)
                {
                    continue;
                }

                // Skip positions where the prop would overlap a puzzle's reserved area.
                if (Array.Exists(puzzleSpawnPositions, puzzlePosition =>
                    position.DistanceSquaredTo(puzzlePosition) <
                        puzzleClearance * puzzleClearance))
                {
                    continue;
                }

                sprite.Position = position;
                AddChild(sprite);
                placed = true;
                break;
            }

            // Free the unused sprite if every placement attempt failed.
            if (!placed)
                sprite.Free();
        }
    }

}