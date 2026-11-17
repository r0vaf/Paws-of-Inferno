namespace PawsofInferno.scripts;

using Godot;

public partial class PuzzleWaitInSmallCircle : RewardPuzzle
{
    [ExportGroup("PuzzleSettings")]
    [Export] private float _puzzleRadius = 100f;

    [ExportGroup("VisualSettings")]
    [Export] private Color _rangeFillColor = new(0.65f, 0.30f, 0.95f, 0.25f);
    [Export] private GpuParticles2D _rangeSparkles;
    private bool _showRange;

    private PlayerCharacter player;
    private Timer _holdTimer;

    public override void _Ready()
    {
        var collisionShape = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
        _holdTimer = GetNodeOrNull<Timer>("HoldTimer");

        if (collisionShape is null || _holdTimer is null)
        {
            GD.PushError($"{Name} needs CollisionShape2D and HoldTimer children.");
            return;
        }

        // Use the same radius for the trigger, fill, border, and sparkle ring.
        collisionShape.Shape = new CircleShape2D { Radius = _puzzleRadius };

        if (_rangeSparkles?.ProcessMaterial is ParticleProcessMaterial material)
        {
            // Resize a copy so other puzzles can keep using the original material.
            var ring = (ParticleProcessMaterial)material.Duplicate();
            ring.EmissionRingRadius = _puzzleRadius;
            ring.EmissionRingInnerRadius = Mathf.Max(0f, _puzzleRadius - 6f);
            ring.Gravity = Vector3.Zero;
            _rangeSparkles.ProcessMaterial = ring;

            // Match the fill color while keeping the sparkles fully opaque.
            _rangeSparkles.SelfModulate = new Color(
                _rangeFillColor.R, _rangeFillColor.G, _rangeFillColor.B);
        }

        SetRangeActive(false);
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
        _holdTimer.Timeout += OnHoldCompleted;
    }

    public override void _Process(double delta)
    {
        // Redraw each frame while the countdown is visible.
        if (_showRange)
            QueueRedraw();
    }

    private void OnBodyEntered(Node2D body)
    {
        // Only a living player can start the countdown.
        if (body is not PlayerCharacter enteredPlayer || !enteredPlayer.Alive)
            return;

        player = enteredPlayer;
        _holdTimer.Start();
        SetRangeActive(true);
    }

    private void OnBodyExited(Node2D body)
    {
        if (body != player) return;

        // The next entry starts again from the timer's full Wait Time.
        player = null;
        _holdTimer.Stop();
        SetRangeActive(false);
    }

    private void OnHoldCompleted()
    {
        SetRangeActive(false);

        // Complete the puzzle only if the player is still inside and alive.
        if (!IsInstanceValid(player) || !player.Alive) return;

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
        if (!_showRange) return;

        DrawCircle(Vector2.Zero, _puzzleRadius, _rangeFillColor);

        const float borderWidth = 4f;
        const int segments = 64;

        // Start at the top of the circle and fill clockwise.
        float startAngle = -Mathf.Pi / 2f;

        // Convert the timer's remaining time to a fraction completed.
        float progress = Mathf.Clamp(
            1f - (float)(_holdTimer.TimeLeft / _holdTimer.WaitTime), 0f, 1f);

        var trackColor = new Color(
            _rangeFillColor.R, _rangeFillColor.G, _rangeFillColor.B, 0.35f);
        var progressColor = new Color(
            _rangeFillColor.R, _rangeFillColor.G, _rangeFillColor.B);

        // Draw the faint outline first, then overlay the completed part.
        DrawArc(Vector2.Zero, _puzzleRadius, startAngle, startAngle + Mathf.Tau,
            segments, trackColor, borderWidth, true);

        if (progress > 0f)
        {
            DrawArc(Vector2.Zero, _puzzleRadius, startAngle,
                startAngle + Mathf.Tau * progress,
                segments, progressColor, borderWidth, true);
        }
    }
}