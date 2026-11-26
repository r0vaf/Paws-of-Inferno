namespace PawsofInferno.scripts;

using Godot;

public partial class PuzzleWaitInSmallCircle : RewardPuzzle
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("PuzzleSettings")]
    [Export] private float _puzzleRadius = 100f;
    [Export(PropertyHint.Range, "0.1,120,0.1,or_greater")]
    private float _holdTime = 5f;

    [ExportSubgroup("VisualSettings")]
    [Export] private Color _rangeFillColor = new(0.65f, 0.30f, 0.95f, 0.25f);

    [ExportGroup("Imports")]
    [Export] private Sprite2D _sprite;
    [Export] private CollisionShape2D _collisionShape;
    [Export] private Timer _holdTimer;
    [Export] private GpuParticles2D _rangeSparkles;

    private PuzzleState _state = PuzzleState.Waiting;
    private PlayerCharacter _player;

    public override void _Ready()
    {
        if (!IsInstanceValid(_sprite) ||
            !IsInstanceValid(_collisionShape) ||
            !IsInstanceValid(_holdTimer))
        {
            GD.PushError(
                $"{Name}: assign Sprite, Collision Shape, and Hold Timer.");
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

        // Keep the trigger and visuals at the same radius.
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
        _holdTimer.Timeout += OnHoldCompleted;

        SetState(PuzzleState.Waiting);
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    public override void _Process(double delta)
    {
        if (_state != PuzzleState.Active)
            return;

        if (!IsInstanceValid(_player) || !_player.Alive)
        {
            StopCountdown();
            return;
        }

        // Refresh the progress border while the timer runs.
        QueueRedraw();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (IsCompleted || IsQueuedForDeletion() ||
            IsInstanceValid(_player) ||
            body is not PlayerCharacter enteredPlayer || !enteredPlayer.Alive)
            return;

        _player = enteredPlayer;
        _holdTimer.Start();
        SetState(PuzzleState.Active);

        if (DEBUG)
            GD.Print($"{Name}: Player entered. Countdown started.");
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
        SetState(PuzzleState.Waiting);
    }

    private void OnHoldCompleted()
    {
        bool canComplete = !IsCompleted && !IsQueuedForDeletion() &&
            IsInstanceValid(_player) && _player.Alive;

        StopCountdown();

        if (!canComplete)
            return;

        SetState(PuzzleState.Finished);

        // Award the key through the parent, but keep this puzzle visible.
        CompletePuzzle(removePuzzle: false);

        if (DEBUG)
            GD.Print($"{Name}: Puzzle finished.");
    }

    private void SetState(PuzzleState state)
    {
        // A finished puzzle cannot return to Waiting or Active.
        if (_state == PuzzleState.Finished)
            return;

        _state = state;

        if (IsInstanceValid(_sprite))
        {
            // Change the state column while preserving the selected sprite row.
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
            1f - (float)(_holdTimer.TimeLeft / _holdTimer.WaitTime),
            0f, 1f);

        var trackColor = new Color(_rangeFillColor, 0.35f);
        var progressColor = new Color(_rangeFillColor, 1f);

        DrawCircle(Vector2.Zero, _puzzleRadius, _rangeFillColor);

        DrawArc(
            Vector2.Zero, _puzzleRadius,
            startAngle, startAngle + Mathf.Tau,
            segments, trackColor, borderWidth, true);

        // Fill clockwise from the top as the countdown progresses.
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
        StopCountdown();

        if (IsInstanceValid(_holdTimer))
            _holdTimer.Timeout -= OnHoldCompleted;
    }
}