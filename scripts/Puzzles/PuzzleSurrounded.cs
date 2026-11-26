namespace PawsofInferno.scripts;

using System;
using System.Collections.Generic;
using Godot;

public partial class PuzzleSurrounded : RewardPuzzle
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("PuzzleSettings")]
    [Export] private int EnemyCount = 12;
    [Export] private float SpawnRadius = 200f;

    [ExportSubgroup("VisualSettings")]
    [Export] private Color EnemyTint = new(0.85f, 0.65f, 1f, 1f);

    [ExportGroup("Imports")]
    [Export] private PackedScene EnemyScene;
    [Export] private Sprite2D _sprite;
    [Export] private AudioStreamPlayer _enemySpawnSFX;

    private readonly Dictionary<EnemyTemplate, Action> _remainingEnemies = new();

    private PuzzleState _state = PuzzleState.Waiting;
    private bool _activated;
    private bool _spawning;

    public override void _Ready()
    {
        if (!IsInstanceValid(EnemyScene) || !IsInstanceValid(_sprite))
        {
            GD.PushError($"{Name}: assign Enemy Scene and Sprite.");
            return;
        }

        if (_sprite.Hframes < 6)
        {
            GD.PushError($"{Name}: Sprite needs at least 6 horizontal frames.");
            return;
        }

        if (EnemyCount < 1 || SpawnRadius <= 0f)
        {
            GD.PushError($"{Name}: Enemy Count and Spawn Radius must be positive.");
            return;
        }

        SetState(PuzzleState.Waiting);
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (IsCompleted || IsQueuedForDeletion() || _activated ||
            body is not PlayerCharacter player || !player.Alive)
            return;

        // Reserve activation immediately to prevent duplicate spawns.
        _activated = true;
        SetState(PuzzleState.Active);

        if (DEBUG)
            GD.Print($"{Name}: Challenge activated.");

        // Snapshot the player's position and spawn after the physics callback.
        Vector2 center = player.GlobalPosition;
        Callable.From(() => SpawnEnemies(center)).CallDeferred();
    }

    private void SpawnEnemies(Vector2 center)
    {
        if (IsCompleted || IsQueuedForDeletion())
            return;

        // Enemies belong to the level and remain active if the player leaves.
        if (GetTree().CurrentScene is not Node2D level)
        {
            GD.PushError($"{Name}: the current level needs a Node2D root.");
            ResetActivation();
            return;
        }

        var enemies = new List<EnemyTemplate>(EnemyCount);

        // Validate all instances before adding any enemies to the level.
        for (int index = 0; index < EnemyCount; index++)
        {
            Node instance = EnemyScene.Instantiate();

            if (instance is not EnemyTemplate enemy)
            {
                instance.Free();

                foreach (EnemyTemplate prepared in enemies)
                    prepared.Free();

                GD.PushError($"{Name}: Enemy Scene needs an EnemyTemplate root.");
                ResetActivation();
                return;
            }

            enemies.Add(enemy);
        }

        _spawning = true;

        // Track every enemy before AddChild runs any enemy's _Ready().
        foreach (EnemyTemplate enemy in enemies)
        {
            Action onDied = () => OnEnemyDied(enemy);
            _remainingEnemies.Add(enemy, onDied);
            enemy.onDied += onDied;
        }

        for (int index = 0; index < enemies.Count; index++)
        {
            EnemyTemplate enemy = enemies[index];

            // Space enemies evenly around the player's activation position.
            float angle = Mathf.Tau * index / enemies.Count;
            Vector2 offset = Vector2.Right.Rotated(angle) * SpawnRadius;

            enemy.Position = level.ToLocal(center + offset);
            enemy.Modulate *= EnemyTint;
            level.AddChild(enemy);
        }

        _enemySpawnSFX?.Play();
        _spawning = false;

        if (DEBUG)
            GD.Print($"{Name}: Spawned {enemies.Count} challenge enemies.");

        // An enemy could die during initialization.
        TryCompletePuzzle();
    }

    private void ResetActivation()
    {
        // Allow another attempt after leaving and re-entering the trigger.
        _activated = false;
        SetState(PuzzleState.Waiting);
    }

    private void OnEnemyDied(EnemyTemplate enemy)
    {
        // Only this challenge's enemies count, and each death counts once.
        if (!_remainingEnemies.Remove(enemy, out Action onDied))
            return;

        if (IsInstanceValid(enemy))
            enemy.onDied -= onDied;

        if (DEBUG)
            GD.Print($"{Name}: Enemy defeated. Remaining: {_remainingEnemies.Count}");

        TryCompletePuzzle();
    }

    private void TryCompletePuzzle()
    {
        if (!_activated || _spawning || IsCompleted ||
            IsQueuedForDeletion() || _remainingEnemies.Count > 0)
            return;

        SetState(PuzzleState.Finished);

        // Award the key through the parent while keeping the puzzle visible.
        CompletePuzzle(removePuzzle: false);

        if (DEBUG)
            GD.Print($"{Name}: All challenge enemies defeated.");
    }

    private void SetState(PuzzleState state)
    {
        // Finished puzzles cannot be reactivated.
        if (_state == PuzzleState.Finished)
            return;

        _state = state;

        if (IsInstanceValid(_sprite))
        {
            // Preserve the selected row and change only the state column.
            _sprite.FrameCoords = new Vector2I(
                (int)state, _sprite.FrameCoords.Y);
        }
    }

    public override void _ExitTree()
    {
        // Disconnect surviving enemies when leaving the level.
        foreach (var entry in _remainingEnemies)
        {
            if (IsInstanceValid(entry.Key))
                entry.Key.onDied -= entry.Value;
        }

        _remainingEnemies.Clear();
    }
}