namespace PawsofInferno.scripts;

using System;
using Godot;

public partial class HordSpawning : Node {
	
	const bool DEBUG = true;


	[ExportSubgroup("Enemies")]
	[Export] private PackedScene[] enemyScenes;

	[ExportSubgroup("Wave Settings  ")]

	[Export] private float[] waveRates = {1.0f, 1.2f, 1.5f, 1.8f, 2.0f};

	/// 5 waves, increasing enemy spawn rate, each wave is one minute
	/// 
	/// 
	
	// This is technically a constant, but we are using Export to make it adjustable in the editor.
	[Export] private int MAX_ENEMIES = 100;



	private PlayerLevelCharacter playerCharacter;

	private int _wave;
	private int _currentEnemies;


	private float timer  = 0f;
	private float spawnTimer = 5f;

	public override void _Ready() {

		// Get the player character from the scene tree.
		// Please update if the name of the player character group changes.
		playerCharacter = GetTree().GetFirstNodeInGroup("Player") as PlayerLevelCharacter;
	}
	

	public override void _Process(double delta) {
		timer += (float)delta;

		if (timer >= spawnTimer) {
			timer -= spawnTimer;
			SpawnEnemy();
		}
	}

	private void SpawnEnemy() {
		// Check if the maximum number of enemies has been reached.
		if (_currentEnemies >= MAX_ENEMIES) {
			return;
		}

		// Check if there are any enemy scenes available to spawn.
		// This avoids trying to spawn an enemy when no enemy scenes are available.
		if (enemyScenes.Length == 0) {
			return;
		}

		if (playerCharacter == null)
		{
			GD.PrintErr("PLAYER IS NULL!");
			return;
		}

		// For now we are doing random selection of enemy scenes.
		// Will update later for wave management
		var enemyScene = enemyScenes[GD.Randi() % enemyScenes.Length];
		var enemyInstance = enemyScene.Instantiate() as Node2D;
		if (enemyInstance != null) {
			if (DEBUG) { GD.Print("Spawning enemy instance: ", enemyInstance); }

			// Configure the enemy instance before adding it to the scene.
			AddChild(enemyInstance);

			// Increase the size of the enemy x4.
			enemyInstance.Scale *= 4;

			// Pick a random angle around the player.
			float angle = (float)GD.RandRange(0, Math.Tau);

			// set the distance from the player.
			float distance = 500f;

			// Converts the angle + distance into a position relative to the player.
			Vector2 spawnOffset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

			// Spawn relative to the player.
			enemyInstance.GlobalPosition = playerCharacter.GlobalPosition + spawnOffset;

			if (DEBUG) { GD.Print("Enemy spawned at position: ", enemyInstance.GlobalPosition); }

			_currentEnemies++;
		}
	}
}
