namespace PawsofInferno.scripts;

using Godot;

public partial class PuzzleDefeatAnyEnemies : RewardPuzzle
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("PuzzleSettings")]
    [Export] private float _puzzleRadius = 200f;
    [Export] private int _enemiesRequired = 25;

    [ExportSubgroup("VisualSettings")]
    [Export] private Color _rangeFillColor = new(0.15f, 0.78f, 0.70f, 0.25f);

    [ExportGroup("Imports")]
    [Export] private Sprite2D _sprite;
    [Export] private CollisionShape2D _collisionShape;
    [Export] private GpuParticles2D _rangeSparkles;

    private PuzzleState _state = PuzzleState.Waiting;
    private PlayerCharacter _player;
    private int _enemiesDefeated;

    public override void _Ready()
    {
        if (!IsInstanceValid(_sprite) || !IsInstanceValid(_collisionShape))
        {
            GD.PushError($"{Name}: assign Sprite and Collision Shape.");
            return;
        }

        if (_sprite.Hframes < 6)
        {
            GD.PushError($"{Name}: Sprite needs at least 6 horizontal frames.");
            return;
        }

        if (_puzzleRadius <= 0f || _enemiesRequired < 1)
        {
            GD.PushError(
                $"{Name}: Puzzle Radius and Enemies Required must be positive.");
            return;
        }

        // Keep the trigger, fill, border, and particles at the same radius.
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

        SetState(PuzzleState.Waiting);
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (IsCompleted || IsQueuedForDeletion() ||
            IsInstanceValid(_player) ||
            body is not PlayerCharacter enteredPlayer || !enteredPlayer.Alive)
            return;

        _player = enteredPlayer;
        _player.onKilledOtherCharacter += OnEnemyKilled;
        SetState(PuzzleState.Active);

        if (DEBUG)
            GD.Print($"{Name}: Player entered puzzle area.");
    }

    private void OnBodyExited(Node2D body)
    {
        if (body != _player)
            return;

        StopTrackingPlayer();

        if (DEBUG)
            GD.Print($"{Name}: Player exited puzzle area.");
    }

    private void StopTrackingPlayer()
    {
        if (IsInstanceValid(_player))
            _player.onKilledOtherCharacter -= OnEnemyKilled;

        // Leaving preserves earned kills but stops counting new ones.
        _player = null;
        SetState(PuzzleState.Waiting);
    }

    private void OnEnemyKilled(CharacterTemplate other)
    {
        if (IsCompleted || IsQueuedForDeletion() ||
            !IsInstanceValid(_player) || !_player.Alive)
            return;

        // The player must be inside; the defeated enemy can be anywhere.
        _enemiesDefeated++;
        QueueRedraw();

        if (DEBUG)
        {
            GD.Print(
                $"{Name}: Enemies defeated: {_enemiesDefeated}/{_enemiesRequired}");
        }

        if (_enemiesDefeated < _enemiesRequired)
            return;

        StopTrackingPlayer();
        SetState(PuzzleState.Finished);

        // Award the key while keeping the finished puzzle visible.
        CompletePuzzle(removePuzzle: false);

        if (DEBUG)
            GD.Print($"{Name}: Puzzle finished.");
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

        if (IsInstanceValid(_rangeSparkles))
            _rangeSparkles.Emitting = state == PuzzleState.Active;

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_state != PuzzleState.Active)
            return;

        const float borderWidth = 4f;
        const int segments = 64;

        float startAngle = -Mathf.Pi / 2f;
        float progress = Mathf.Clamp(
            (float)_enemiesDefeated / _enemiesRequired, 0f, 1f);

        var trackColor = new Color(_rangeFillColor, 0.35f);
        var progressColor = new Color(_rangeFillColor, 1f);

        DrawCircle(Vector2.Zero, _puzzleRadius, _rangeFillColor);

        // Draw the faint track, then fill clockwise as kills are earned.
        DrawArc(
            Vector2.Zero, _puzzleRadius,
            startAngle, startAngle + Mathf.Tau,
            segments, trackColor, borderWidth, true);

        if (progress > 0f)
        {
            DrawArc(
                Vector2.Zero, _puzzleRadius,
                startAngle, startAngle + Mathf.Tau * progress,
                segments, progressColor, borderWidth, true);
        }
    }

    public override void _ExitTree()
    {
        // Disconnect from the player when leaving the level.
        StopTrackingPlayer();
    }
}