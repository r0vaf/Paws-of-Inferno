namespace PawsofInferno.scripts;

using System;
using System.Collections.Generic;
using Godot;

public partial class PuzzleSurrounded : RewardPuzzle
{
    [ExportGroup("Puzzle Settings")]
    [Export] private PackedScene EnemyScene;
    [Export] private int EnemyCount = 12;
    [Export] private float SpawnRadius = 200f;

    [ExportGroup("Visual Settings")]
    [Export] private Color EnemyTint = new(0.85f, 0.65f, 1f, 1f);
    [Export] private Color ActiveColor = new(1f, 0.55f, 0.35f, 1f);

    private readonly Dictionary<EnemyTemplate, Action> _remainingEnemies = new();

    [ExportGroup("Imports")]
    [Export] private AudioStreamPlayer _enemySpawnSFX;

    private bool _activated;
    private bool _spawning;
    private bool _completed;

    public override void _Ready()
    {
        if (EnemyScene == null || EnemyCount < 1 || SpawnRadius <= 0f)
        {
            GD.PushError(
                $"{GetPath()}: Assign an enemy scene, a positive enemy count, " +
                "and a positive spawn radius.");
            return;
        }

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_activated || body is not PlayerCharacter player || !player.Alive)
            return;

        // Reserve activation immediately so another overlap cannot start it twice.
        _activated = true;
        Vector2 center = player.GlobalPosition;

        // Add enemy collision bodies after the physics callback finishes.
        Callable.From(() => SpawnEnemies(center)).CallDeferred();
    }

    private void SpawnEnemies(Vector2 center)
    {
        var enemies = new List<EnemyTemplate>();

        // Prepare every enemy before adding any of them to the level.
        for (int index = 0; index < EnemyCount; index++)
        {
            Node instance = EnemyScene.Instantiate();

            if (instance is not EnemyTemplate enemy)
            {
                instance.Free();

                foreach (EnemyTemplate prepared in enemies)
                    prepared.Free();

                GD.PushError($"{GetPath()}: Enemy Scene needs an EnemyTemplate root.");
                return;
            }

            enemies.Add(enemy);
        }

        _spawning = true;

        foreach (EnemyTemplate enemy in enemies)
        {
            Action onDied = () => OnEnemyDied(enemy);
            _remainingEnemies.Add(enemy, onDied);
            enemy.onDied += onDied;
        }

        Node2D level = GetTree().CurrentScene as Node2D;
        if (level == null)
        {
            foreach (EnemyTemplate enemy in enemies)
            {
                enemy.onDied -= _remainingEnemies[enemy];
                enemy.Free();
            }

            _remainingEnemies.Clear();
            _spawning = false;
            GD.PushError($"{GetPath()}: The current level needs a Node2D root.");
            return;
        }

        for (int index = 0; index < enemies.Count; index++)
        {
            EnemyTemplate enemy = enemies[index];

            // Equal angle spacing forms a ring around the activation position.
            float angle = Mathf.Tau * index / enemies.Count;
            Vector2 offset = Vector2.Right.Rotated(angle) * SpawnRadius;

            enemy.Position = level.ToLocal(center + offset);
            enemy.Modulate *= EnemyTint;
            level.AddChild(enemy);
        }

        GetNode<Sprite2D>("Sprite2D").Modulate = ActiveColor;

        _enemySpawnSFX?.Play();
        _spawning = false;
        TryCompletePuzzle();
    }

    private void OnEnemyDied(EnemyTemplate enemy)
    {
        // Removing the enemy also prevents counting its death twice.
        if (!_remainingEnemies.Remove(enemy, out Action onDied))
            return;

        enemy.onDied -= onDied;
        TryCompletePuzzle();
    }

    private void TryCompletePuzzle()
    {
        if (_spawning || _completed || _remainingEnemies.Count > 0)
            return;

        _completed = true;
        CompletePuzzle();
    }

    public override void _ExitTree()
    {
        foreach (var entry in _remainingEnemies)
        {
            if (IsInstanceValid(entry.Key))
                entry.Key.onDied -= entry.Value;
        }

        _remainingEnemies.Clear();
    }
}