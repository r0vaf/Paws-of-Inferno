namespace PawsofInferno.scripts;

using Godot;

public partial class PuzzleFightTheBoss : RewardPuzzle
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("PuzzleSettings")]
    [Export] private float _puzzleRadius = 200f;
    [Export(PropertyHint.Range, "0.1,120,0.1,or_greater")]
    private float _holdTime = 3f;

    [ExportSubgroup("VisualSettings")]
    [Export] private Color _rangeFillColor = new(1f, 0.85f, 0.15f, 0.25f);

    [ExportGroup("Imports")]
    [Export] private Sprite2D _sprite;
    [Export] private PackedScene _bossScene;
    [Export] private Marker2D _bossSpawnMarker;
    [Export] private CollisionShape2D _collisionShape;
    [Export] private Timer _holdTimer;
    [Export] private GpuParticles2D _rangeSparkles;
    [Export] private AudioStreamPlayer _bossSpawnSFX;

    private PuzzleState _state = PuzzleState.Waiting;
    private PlayerCharacter _player;
    private CharacterTemplate _boss;

    private bool _bossSpawned;
    private bool _bossAlive;
    private bool _showRange;

    public bool BossAlive => _bossAlive;
    public bool BossDefeated => _bossSpawned && !_bossAlive;

    public override void _Ready()
    {
        if (!IsInstanceValid(_sprite) ||
            !IsInstanceValid(_collisionShape) ||
            !IsInstanceValid(_holdTimer) ||
            !IsInstanceValid(_bossScene) ||
            !IsInstanceValid(_bossSpawnMarker))
        {
            GD.PushError(
                $"{Name}: assign Sprite, Collision Shape, Hold Timer, " +
                "Boss Scene, and Boss Spawn Marker.");
            return;
        }

        if (_sprite.Hframes < 6)
        {
            GD.PushError($"{Name}: Sprite needs at least 6 horizontal frames.");
            return;
        }

        if (_puzzleRadius <= 0f || _holdTime <= 0f)
        {
            GD.PushError($"{Name}: Puzzle Radius and Hold Time must be positive.");
            return;
        }

        // Keep the trigger and range visuals at the same radius.
        _collisionShape.Shape = new CircleShape2D
        {
            Radius = _puzzleRadius
        };

        if (_rangeSparkles?.ProcessMaterial is ParticleProcessMaterial material)
        {
            // Copy the material so other puzzle instances are unaffected.
            var ring = (ParticleProcessMaterial)material.Duplicate();
            ring.EmissionRingRadius = _puzzleRadius;
            ring.EmissionRingInnerRadius = Mathf.Max(0f, _puzzleRadius - 6f);
            ring.Gravity = Vector3.Zero;

            _rangeSparkles.ProcessMaterial = ring;
            _rangeSparkles.SelfModulate = new Color(_rangeFillColor, 1f);
        }

        _holdTimer.Stop();
        _holdTimer.OneShot = true;
        _holdTimer.WaitTime = _holdTime;
        _holdTimer.Timeout += SpawnBoss;

        SetState(PuzzleState.Waiting);
        SetRangeActive(false);

        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _Process(double delta)
    {
        // Once summoned, the boss fight continues without the player in the circle.
        if (_bossSpawned || !_showRange)
            return;

        if (!IsInstanceValid(_player) || !_player.Alive)
            StopCountdown();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (IsCompleted || IsQueuedForDeletion() || _bossSpawned ||
            IsInstanceValid(_player) ||
            body is not PlayerCharacter enteredPlayer || !enteredPlayer.Alive)
            return;

        _player = enteredPlayer;
        _holdTimer.Start();

        SetState(PuzzleState.Active);
        SetRangeActive(true);

        if (DEBUG)
            GD.Print($"{Name}: Player entered. Boss countdown started.");
    }

    private void OnBodyExited(Node2D body)
    {
        if (body != _player)
            return;

        StopCountdown();

        if (DEBUG)
            GD.Print($"{Name}: Player exited. Countdown reset.");
    }

    private void StopCountdown()
    {
        if (IsInstanceValid(_holdTimer))
            _holdTimer.Stop();

        _player = null;
        SetRangeActive(false);

        // Leaving only resets the puzzle before the boss has spawned.
        if (!_bossSpawned)
            SetState(PuzzleState.Waiting);
    }

    private void SpawnBoss()
    {
        bool canSpawn = !IsCompleted && !IsQueuedForDeletion() &&
            !_bossSpawned && IsInstanceValid(_player) && _player.Alive;

        StopCountdown();

        if (!canSpawn)
            return;

        // The boss belongs to the same parent as the puzzle.
        if (GetParent() is not Node2D level)
        {
            GD.PushError($"{Name}: the puzzle needs a Node2D parent.");
            return;
        }

        Node instance = _bossScene.Instantiate();

        if (instance is not CharacterTemplate boss)
        {
            instance.Free();
            GD.PushError($"{Name}: Boss Scene needs a CharacterTemplate root.");
            return;
        }

        _boss = boss;
        _bossSpawned = true;
        _bossAlive = true;
        SetState(PuzzleState.Active);

        // Subscribe before AddChild runs the boss's _Ready().
        _boss.onDied += OnBossDied;
        _boss.Position = level.ToLocal(_bossSpawnMarker.GlobalPosition);
        level.AddChild(_boss);

        _bossSpawnSFX?.Play();

        if (DEBUG)
            GD.Print($"{Name}: Boss spawned.");
    }

    private void OnBossDied()
    {
        if (!_bossAlive || IsCompleted || IsQueuedForDeletion())
            return;

        _bossAlive = false;

        if (IsInstanceValid(_boss))
            _boss.onDied -= OnBossDied;

        SetRangeActive(false);
        SetState(PuzzleState.Finished);

        // Award the key while keeping the finished puzzle visible.
        CompletePuzzle(removePuzzle: false);

        if (DEBUG)
            GD.Print($"{Name}: Boss defeated. Puzzle finished.");
    }

    private void SetState(PuzzleState state)
    {
        // Finished puzzles cannot return to Waiting or Active.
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
        StopCountdown();

        if (IsInstanceValid(_holdTimer))
            _holdTimer.Timeout -= SpawnBoss;

        if (IsInstanceValid(_boss))
            _boss.onDied -= OnBossDied;
    }
}