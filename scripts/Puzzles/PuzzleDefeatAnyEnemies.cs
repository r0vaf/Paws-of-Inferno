namespace PawsofInferno.scripts;

using Godot;

public partial class PuzzleDefeatAnyEnemies : RewardPuzzle
{
	[ExportSubgroup("PuzzleSettings")]
	[Export] private float _puzzleRadius;
	[Export] private int _enemiesRequired;
	private int _enemiesDefeated;

	[ExportGroup("VisualSettings")]
	[Export] private GpuParticles2D _rangeSparkles;
	[Export] private Color _rangeFillColor = new(0.15f, 0.78f, 0.70f, 0.25f);
	private bool _showRange;

	private PlayerCharacter player;
	private bool _awardGiven;

	public override void _Ready()
	{
		var collisionShape = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
		if (collisionShape is null)
		{
			GD.PushError($"{Name} needs a CollisionShape2D child.");
			return;
		}

		// Use the exported radius for both the collision shape and the visuals.
		collisionShape.Shape = new CircleShape2D { Radius = _puzzleRadius };

		if (_rangeSparkles?.ProcessMaterial is ParticleProcessMaterial material)
		{
			// Resize a copy so other puzzles can keep using the original material.
			var ring = (ParticleProcessMaterial)material.Duplicate();
			ring.EmissionRingRadius = _puzzleRadius;
			ring.EmissionRingInnerRadius = Mathf.Max(0f, _puzzleRadius - 6f);
			_rangeSparkles.ProcessMaterial = ring;
		}

		SetRangeActive(false);
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (_awardGiven || IsInstanceValid(player) ||
			body is not PlayerCharacter enteredPlayer)
		{
			return;
		}

		// Listen for kills while this player overlaps the puzzle.
		player = enteredPlayer;
		player.onKilledOtherCharacter += OnEnemyKilled;
		SetRangeActive(true);
	}

	private void OnBodyExited(Node2D body)
	{
		if (body != player) return;

		// Stop counting kills until the player comes back.
		player.onKilledOtherCharacter -= OnEnemyKilled;
		player = null;
		SetRangeActive(false);
	}

	private void OnEnemyKilled(CharacterTemplate other)
	{
		if (_awardGiven) return;

		_enemiesDefeated++;
		if (_enemiesDefeated < _enemiesRequired) return;

		// Prevent another kill in the same frame from completing the puzzle twice.
		_awardGiven = true;
		GD.Print("Puzzle completed!");
		CompletePuzzle();
	}

	private void SetRangeActive(bool active)
	{
		_showRange = active;

		if (IsInstanceValid(_rangeSparkles))
			_rangeSparkles.Emitting = active;

		QueueRedraw();
	}

	public override void _Draw()
	{
		if (_showRange)
			DrawCircle(Vector2.Zero, _puzzleRadius, _rangeFillColor);
	}

	public override void _ExitTree()
	{
		// The puzzle can finish while the player is still inside.
		if (IsInstanceValid(player))
			player.onKilledOtherCharacter -= OnEnemyKilled;
	}
}
