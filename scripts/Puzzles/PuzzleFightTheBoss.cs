namespace PawsofInferno.scripts;

using Godot;

public partial class PuzzleFightTheBoss : RewardPuzzle
{
	[ExportGroup("PuzzleSettings")]
	[Export] private float _puzzleRadius = 200f;

	[Export] private PackedScene _bossScene;
	[Export] private Marker2D _bossSpawnMarker;
	private bool _bossSpawned;
	private bool _bossAlive;
	private CharacterTemplate _boss;

	[ExportGroup("VisualSettings")]
	[Export] private Color _rangeFillColor = new(1f, 0.85f, 0.15f, 0.25f);
	[Export] private GpuParticles2D _rangeSparkles;
	private bool _showRange;

	[ExportGroup("Imports")]
	[Export] private AudioStreamPlayer _bossSpawnSFX;

	private PlayerCharacter player;
	private Timer _holdTimer;

	public bool BossAlive => _bossAlive;
	public bool BossDefeated => _bossSpawned && !_bossAlive;

	public override void _Ready()
	{
		// Use the same radius for the trigger, yellow fill, and particle ring.
		GetNode<CollisionShape2D>("CollisionShape2D").Shape =
			new CircleShape2D { Radius = _puzzleRadius };

		// The Timer node's Wait Time controls how long the player must stay.
		_holdTimer = GetNode<Timer>("HoldTimer");

		if (_rangeSparkles?.ProcessMaterial is ParticleProcessMaterial material)
		{
			// Give this puzzle its own material before changing the ring size.
			var ring = (ParticleProcessMaterial)material.Duplicate();
			ring.EmissionRingRadius = _puzzleRadius;
			ring.EmissionRingInnerRadius = Mathf.Max(0f, _puzzleRadius - 6f);
			ring.Gravity = Vector3.Zero;

			_rangeSparkles.ProcessMaterial = ring;
			_rangeSparkles.SelfModulate = new Color(1f, 0.85f, 0.15f);
			_rangeSparkles.Emitting = false;
		}

		// Error if the boss scene or spawn marker is not assigned.
		if (_bossScene is null || _bossSpawnMarker is null)
		{
			GD.PushError(
				$"{GetPath()} | Boss Scene missing: {_bossScene is null} | " +
				$"Boss Spawn Marker missing: {_bossSpawnMarker is null}");
			return;
		}

		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
		_holdTimer.Timeout += SpawnBoss;
	}

	private void OnBodyEntered(Node2D body)
	{
		// Only the player can activate the spot, and it can spawn one boss.
		if (_bossSpawned || body is not PlayerCharacter enteredPlayer || !enteredPlayer.Alive)
			return;

		player = enteredPlayer;
		_holdTimer.Start();
		SetRangeActive(true);
	}

	private void OnBodyExited(Node2D body)
	{
		if (body != player) return;

		// Stepping out resets the countdown for the next entry.
		player = null;
		_holdTimer.Stop();
		SetRangeActive(false);
	}

	private void SpawnBoss()
	{
		SetRangeActive(false);

		if (_bossSpawned || !IsInstanceValid(player) || !player.Alive)
			return;

		_boss = _bossScene.Instantiate<CharacterTemplate>();

		// Listen to this boss before adding it to the level.
		_boss.onDied += OnBossDied;
		_bossSpawned = true;
		_bossAlive = true;

		var level = (Node2D)GetParent();
		_boss.Position = level.ToLocal(_bossSpawnMarker.GlobalPosition);

		// ----- BOSS CHANGES HERE ----- ///





		// ----- END BOSS CHANGES ----- ///
		_bossSpawnSFX?.Play();
		level.AddChild(_boss);
	}

	private void OnBossDied()
	{
		_bossAlive = false;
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
		// The boss is a child of the level and can outlive this puzzle node.
		if (IsInstanceValid(_boss))
			_boss.onDied -= OnBossDied;
	}
}
