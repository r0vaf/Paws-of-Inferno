namespace PawsofInferno.scripts;

using System;
using Godot;

public partial class HordSpawning : Node2D {
	
	const bool DEBUG = true;


	[ExportSubgroup("Enemies")]
	[Export] private PackedScene[] enemyScenes;
	[Export] private PackedScene[] rangedEnemyScenes;

	[Export] private float DistanceFromPlayer;
	
	// This is technically a constant, but we are using Export to make it adjustable in the editor.
	[Export] private int MAX_ENEMIES = 100;

	private PlayerCharacter playerCharacter;
	
	private int _currentEnemies;
	
	//Default spawn cooldown and spawn cooldown during wave
	Timer spawnTimer = new  Timer(){OneShot = false};
	[Export] private float SpawnCooldown;
	[Export] private float WaveSpawnCd;
	
	// Wave timer, sets how much time is between waves and keeps track of that
	Timer waveCDTimer = new Timer(){OneShot = false};
	[Export] private float WaveCD;
	
	// Wave timer, how long does the wave last 
	Timer waveRuntimeTimer = new Timer(){OneShot = false};
	[Export] private float WaveRuntime;

	public override void _Ready() {

		// Get the player character from the scene tree.
		// Please update if the name of the player character group changes.
		playerCharacter = GetTree().GetFirstNodeInGroup("Player") as PlayerCharacter;
		
		AddChild(spawnTimer);
		AddChild(waveCDTimer);
		AddChild(waveRuntimeTimer);
		spawnTimer.Start(SpawnCooldown);
		waveCDTimer.Start(WaveCD);
		spawnTimer.Timeout += SpawnEnemy;
		waveCDTimer.Timeout += startWave;
		waveRuntimeTimer.Timeout += endWave;
	}
	

	public override void _Process(double delta) {
		
	}

	private void startWave()
	{
		waveRuntimeTimer.Start(WaveRuntime);
		spawnTimer.Start(WaveSpawnCd);
	}

	private void endWave()
	{
		waveCDTimer.Start(WaveCD);
		spawnTimer.Start(SpawnCooldown);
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

			// Increase the size of the enemy x2.
			enemyInstance.Scale *= 1;  

			// Pick a random angle around the player.
			float angle = (float)GD.RandRange(0, Math.Tau);

			// Converts the angle + distance into a position relative to the player.
			Vector2 spawnOffset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * DistanceFromPlayer;

			// Spawn relative to the player.
			enemyInstance.GlobalPosition = playerCharacter.GlobalPosition + spawnOffset;

			if (DEBUG) { GD.Print("Enemy spawned at position: ", enemyInstance.GlobalPosition); }

			_currentEnemies++;
		}
	}
}
