namespace PawsofInferno.scripts;

using Godot;
using System;

public partial class PuzzleDefeatAnyEnemies : Area2D {

	[Export] private GpuParticles2D _rangeSparkles;
	[Export] private Color _rangeFillColor = new(0.15f, 0.78f, 0.70f, 0.25f);
	private bool _showRange;
	
	[ExportSubgroup("PuzzleSettings")]
	[Export] private float _puzzleRadius;
	[Export] private int _enemiesRequired;
	private int _enemiesDefeated;
	
	// Grabs the player from the scene
	private PlayerCharacter player;

	public override void _Ready() 
	{
		player = GetTree().GetFirstNodeInGroup("Player") as PlayerCharacter;
		player?.onKilledOtherCharacter += OnEnemyKilled;

		if (_rangeSparkles?.ProcessMaterial is ParticleProcessMaterial material)
		{
			var ring = (ParticleProcessMaterial)material.Duplicate();
			ring.EmissionRingRadius = _puzzleRadius;
			ring.EmissionRingInnerRadius = Mathf.Max(0f, _puzzleRadius - 6f);
			_rangeSparkles.ProcessMaterial = ring;
		}
	}

	public override void _Process(double delta) {
		bool showRange = !_awardGiven && IsPlayerNearby;
		if (_showRange == showRange) return;

		_showRange = showRange;
		_rangeSparkles.Emitting = showRange;
		QueueRedraw();
	}

	public override void _Draw()
	{
		if (_showRange)
		{
			DrawCircle(Vector2.Zero, _puzzleRadius, _rangeFillColor);
		}
	}

	private bool IsPlayerNearby =>
		IsInstanceValid(player) 
		&& GlobalPosition.DistanceTo(player.GlobalPosition) < _puzzleRadius;
	// - Matthew Houle [0461754]

	//we may complete the objective multiple times in a single frame,
	//we only want to give any potential award once
	private bool _awardGiven;
	private void OnEnemyKilled(CharacterTemplate other)
	{
		if (_awardGiven || !IsPlayerNearby) return;
		
		_enemiesDefeated++;

		if (_enemiesDefeated >= _enemiesRequired)
		{
			_awardGiven = true;
			GD.Print("Puzzle completed!");
			QueueFree();
		}
	}

	// Unsubscribe from the player's onKilledOtherCharacter event when exiting the tree to prevent memory leaks.
	// And that one bug with enemies.
	public override void _ExitTree() {
		if (IsInstanceValid(player))
			player.onKilledOtherCharacter -= OnEnemyKilled;
		base._ExitTree();
	}
}
