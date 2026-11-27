namespace PawsofInferno.scripts;

using System.Collections.Generic;
using Godot;

public partial class BioenergySiphon : WeaponTemplate
{
	[ExportGroup("Settings")]
	[Export] private bool DEBUG = false;

	[ExportSubgroup("SiphonSettings")]
	[Export] private int MaxTargets = 1;
	[Export] private int HealingPerTarget = 1;

	[ExportSubgroup("StatIncreases")]
	[Export] private float RangeMultiplier = 1.15f;
	[Export] private float AdditionalDamageMultiplier = 1f;

	[ExportGroup("Imports")]
	[Export] private Area2D _targetArea;
	[Export] private CollisionShape2D _collisionShape;
	[Export] private Timer _tickTimer;
	[Export] private Line2D _beam;
	[Export] private AudioStreamPlayer AttackSFX;

	private CircleShape2D _targetCircle;

	private float DamageMultiplier = 1f;

	private readonly List<EnemyTemplate> _targets = new();
	private readonly List<Line2D> _beams = new();

	public override bool CanLevelUp => Level < MaxWeaponLevel;

	public override void _Ready()
	{
		// Unlocking normally assigns Wielder before adding the weapon.
		Wielder ??= GetParent() as CharacterTemplate;

		if (!IsInstanceValid(Wielder) ||
			!IsInstanceValid(_targetArea) ||
			!IsInstanceValid(_collisionShape) ||
			!IsInstanceValid(_tickTimer) ||
			!IsInstanceValid(_beam))
		{
			GD.PushError(
				$"{Name}: assign Wielder, Target Area, Collision Shape, " +
				"Tick Timer, and Beam.");

			SetProcess(false);
			SetPhysicsProcess(false);
			return;
		}

		if (Range <= 0f || AttackDuration <= 0f)
		{
			GD.PushError($"{Name}: Range and Attack Duration must be positive.");

			SetProcess(false);
			SetPhysicsProcess(false);
			return;
		}

		// Use this weapon's own shape and the inherited Range setting.
        _targetCircle = new CircleShape2D();
        _collisionShape.Shape = _targetCircle;
        UpdateRadius();

        _tickTimer.Stop();
        _tickTimer.OneShot = true;
        _tickTimer.ProcessCallback = Timer.TimerProcessCallback.Physics;

        _beam.ClearPoints();
        _beams.Add(_beam);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsInstanceValid(Wielder) || !Wielder.Alive)
        {
            _targets.Clear();
            _tickTimer.Stop();
            attackFinished();
            return;
        }

        UpdateTargets();
        attack(Wielder._currentStrength, Wielder);
    }

    private bool IsValidTarget(EnemyTemplate enemy, CharacterTemplate wielder)
    {
        return IsInstanceValid(enemy) &&
            !enemy.IsQueuedForDeletion() &&
            enemy.Alive &&
            enemy.MyTeam != wielder.MyTeam &&
            _targetArea.GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition)
                <= Range * Range;
    }

    private void UpdateTargets()
    {
        // Keep connections until their enemies die or leave range.
        _targets.RemoveAll(enemy => !IsValidTarget(enemy, Wielder));

        int limit = Mathf.Max(1, MaxTargets);

        while (_targets.Count > limit)
            _targets.RemoveAt(_targets.Count - 1);

        var candidates = _targetArea.GetOverlappingBodies();

        // Fill unused connections with the nearest available enemies.
        while (_targets.Count < limit)
        {
            EnemyTemplate nearest = null;
            float bestDistance = float.PositiveInfinity;

            foreach (Node2D body in candidates)
            {
                if (body is not EnemyTemplate enemy ||
                    !IsValidTarget(enemy, Wielder) ||
                    _targets.Contains(enemy))
                    continue;

                float distance = _targetArea.GlobalPosition.DistanceSquaredTo(
                    enemy.GlobalPosition);

                if (distance < bestDistance)
                {
                    nearest = enemy;
                    bestDistance = distance;
                }
            }

            if (nearest == null)
                break;

            _targets.Add(nearest);
        }
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (!IsInstanceValid(_tickTimer) ||
            !_tickTimer.IsStopped() ||
            !IsInstanceValid(wielder) ||
            !wielder.Alive ||
            _targets.Count == 0)
            return;

        // AttackDuration controls the interval between damage ticks.
        _tickTimer.Start(AttackDuration);
        AttackSFX?.Play();

        int damage = Mathf.Max(0, Mathf.RoundToInt((Damage + damageBonus * StrengthMultiplier) * DamageMultiplier));
        int healing = 0;

        foreach (EnemyTemplate enemy in _targets)
        {
            if (IsValidTarget(enemy, wielder))
                healing += DrainTarget(enemy, damage, wielder);
        }

        if (wielder is PlayerCharacter player && player.Alive && healing > 0)
            player.heal(healing);

        if (DEBUG)
            GD.Print($"{Name}: Damage per target: {damage}, healing: {healing}");
    }

    private int DrainTarget(
        EnemyTemplate enemy, int damage, CharacterTemplate wielder)
    {
        int healthBefore = Mathf.Max(0, enemy._currentHealth);

        if (!enemy.TakeDamage(damage, MyAttackType, wielder))
            return 0;

        int healthAfter = IsInstanceValid(enemy)
            ? Mathf.Max(0, enemy._currentHealth)
            : 0;

        // Actual health loss accounts for resistance, weakness, and overkill.
        int drainedHealth = Mathf.Clamp(
            healthBefore - healthAfter, 0, healthBefore);

        return Mathf.Min(drainedHealth, Mathf.Max(0, HealingPerTarget));
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(Wielder) || !Wielder.Alive)
        {
            attackFinished();
            return;
        }

        UpdateBeams();
    }

    private void UpdateBeams()
    {
		// Reuse the configured beam's appearance for additional connections.
		while (_beams.Count < _targets.Count)
		{
			var beam = (Line2D)_beam.Duplicate(0);
			beam.Name = $"Beam{_beams.Count + 1}";
			beam.ClearPoints();

			AddChild(beam);
			_beams.Add(beam);
		}

		IsAttacking = false;

		for (int index = 0; index < _beams.Count; index++)
		{
			Line2D beam = _beams[index];
			beam.ClearPoints();

			if (index >= _targets.Count ||
				!IsValidTarget(_targets[index], Wielder))
				continue;

			// Convert world positions into each line's local coordinates.
            beam.AddPoint(beam.ToLocal(_targetArea.GlobalPosition));
            beam.AddPoint(beam.ToLocal(_targets[index].GlobalPosition));

            IsAttacking = true;
        }
    }

    private void UpdateRadius()
    {
        // Keep Range in world units when the scene has uniform scaling.
        float scale = _targetArea.GlobalTransform.X.Length();

        _targetCircle.Radius =
            Mathf.Max(0.01f, Range) / Mathf.Max(0.001f, scale);
    }

    public override void attackFinished()
    {
        foreach (Line2D beam in _beams)
            beam.ClearPoints();

        IsAttacking = false;
    }

	// Beams follow their targets independently of the player's facing.
	public override void updateFaceDirection(FacingDirection facingDirection) { }
}
