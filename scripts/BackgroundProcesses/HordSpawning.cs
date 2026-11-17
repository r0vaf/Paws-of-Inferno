namespace PawsofInferno.scripts;

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class HordSpawning : Node2D
{
    [ExportGroup("Settings")]
    [ExportSubgroup("WaveSettings")]
    // Trickle, Trickle +, Hoard --, Hoard -, Hoard
    [Export] private float[] stageSeconds = { 30f, 30f, 30f, 30f, 30f };
    [Export] private float[] spawnIntervals = { 5f, 3f, 1.5f, 1f, 0.5f };

    [ExportSubgroup("Enemies")]
    [Export] private float DistanceFromPlayer = 150f;
    [Export] private float healthMultiplierPerLoop = 1.25f;
    [Export] private float damageMultiplierPerLoop = 1.20f;
    [Export] private float xpMultiplierPerLoop = 1f;
    [Export] private int MAX_ENEMIES = 100;

    [ExportGroup("Imports")]
    [ExportSubgroup("Enemies")]
    [Export] private PackedScene[] enemyScenes;
    [Export] private PackedScene[] rangedEnemyScenes;

    private readonly Timer stageTimer = new() { OneShot = true };
    private readonly Timer spawnTimer = new();

    private readonly Queue<PackedScene> _meleeQueue = new();
    private readonly Queue<PackedScene> _rangedQueue = new();

    private PlayerCharacter playerCharacter;
    private PackedScene _waveMeleeScene;
    private PackedScene _waveRangedScene;
    private int _currentStage;
    private int _completedLoops;
    private int _currentEnemies;

    // Stage indices start at zero.
    private bool IsHoardStage => _currentStage is >= 2 and <= 4;

    public override void _Ready()
    {
        playerCharacter = GetTree().GetFirstNodeInGroup("Player") as PlayerCharacter;

        AddChild(stageTimer);
        AddChild(spawnTimer);

        stageTimer.Timeout += AdvanceStage;
        spawnTimer.Timeout += SpawnEnemy;

        StartStage();
    }

    private void StartStage()
    {
        // Pick the enemy types once for the whole stage.
        _waveMeleeScene = PickWaveScene(enemyScenes, _meleeQueue, _waveMeleeScene);

        if (IsHoardStage)
        {
            _waveRangedScene = PickWaveScene(
                rangedEnemyScenes, _rangedQueue, _waveRangedScene);
        }

        stageTimer.Start(stageSeconds[_currentStage]);
        spawnTimer.Start(spawnIntervals[_currentStage]);
    }

    private void AdvanceStage()
    {
        _currentStage++;

        if (_currentStage == stageSeconds.Length)
        {
            _currentStage = 0;
            _completedLoops++;
        }

        StartStage();
    }

    private static PackedScene PickWaveScene(
        PackedScene[] pool, Queue<PackedScene> remaining, PackedScene previous)
    {
        if (remaining.Count == 0)
        {
            var scenes = (pool ?? Array.Empty<PackedScene>())
                .Where(scene => scene != null)
                .Distinct()
                .ToArray();

            if (scenes.Length == 0)
                return null;

            Random.Shared.Shuffle(scenes);

            // Avoid repeating the last type across a reshuffle.
            if (scenes.Length > 1 && scenes[0] == previous)
                (scenes[0], scenes[1]) = (scenes[1], scenes[0]);

            foreach (PackedScene scene in scenes)
                remaining.Enqueue(scene);
        }

        return remaining.Dequeue();
    }

    private void SpawnEnemy()
    {
        if (_currentEnemies >= MAX_ENEMIES ||
            !IsInstanceValid(playerCharacter) || !playerCharacter.Alive)
        {
            return;
        }

        PackedScene scene = _waveMeleeScene;

        // When both types are available, give each a 50% chance per spawn.
        if (IsHoardStage && _waveRangedScene != null &&
            (scene == null || Random.Shared.Next(2) == 0))
        {
            scene = _waveRangedScene;
        }

        if (scene == null)
            return;

        var enemy = scene.Instantiate<EnemyTemplate>();

        float angle = (float)GD.RandRange(0.0, Math.Tau);
        Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * DistanceFromPlayer;
        enemy.Position = ToLocal(playerCharacter.GlobalPosition + offset);

        // Scale base stats before the enemy initializes its current stats in _Ready().
        enemy.multiplyBaseHealth(Mathf.Pow(healthMultiplierPerLoop, _completedLoops));
        enemy.multiplyBaseDamage(Mathf.Pow(damageMultiplierPerLoop, _completedLoops));
        enemy.multiplyXPValue(Mathf.Pow(xpMultiplierPerLoop, _completedLoops));

        _currentEnemies++;
        enemy.TreeExited += () => _currentEnemies--;
        AddChild(enemy);
    }
}