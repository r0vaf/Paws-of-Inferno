namespace PawsofInferno.scripts;

using System.Collections.Generic;
using Godot;

public partial class BioenergySiphon : WeaponTemplate
{
	[ExportGroup("Siphon Settings")]
	[Export(PropertyHint.Range, "1,20,1,or_greater")] private int MaxTargets = 1;
	[Export(PropertyHint.Range, "0,100,1,or_greater")] private int HealingPerTarget = 1;

	[ExportGroup("Stat Increases")]
	[Export] private float RangeMultiplier = 1.15f;

	[ExportGroup("Imports")]
	[Export] private AudioStreamPlayer AttackSFX;

	private Area2D _targetArea;
	private CircleShape2D _targetCircle;
	private Timer _tickTimer;
	private readonly List<EnemyTemplate> _targets = new();
	private readonly List<Line2D> _beams = new();

	public override bool CanLevelUp => Level < MaxWeaponLevel;

	// Defaults also supply a name when the unlock menu previews the scene.
	public BioenergySiphon()
	{
		WeaponName = "Bioenergy Siphon";
		Description = "Drain nearby enemies to restore health.";
		Damage = 4;
		Range = 200f;
		AttackDuration = 0.5f;
		MyAttackType = AttackType.MAGIC;
	}

	public override void _Ready()
	{
		_targetArea = GetNode<Area2D>("TargetArea");
		_tickTimer = GetNode<Timer>("TickTimer");
		_tickTimer.Stop();
		_tickTimer.OneShot = true;
		_tickTimer.ProcessCallback = Timer.TimerProcessCallback.Physics;

		// Give each weapon its own shape, with Range as the source of truth.
		var shape = _targetArea.GetNode<CollisionShape2D>("CollisionShape2D");
		_targetCircle = new CircleShape2D();
		shape.Shape = _targetCircle;
		UpdateRadius();

		var beam = GetNode<Line2D>("Beam");
		beam.ClearPoints();
		_beams.Add(beam);
	}

	public override void _PhysicsProcess(double delta)
	{
		CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;
		if (!IsInstanceValid(wielder) || !wielder.Alive)
		{
			_targets.Clear();
			_tickTimer.Stop();
			ClearBeams();
			return;
		}

		UpdateTargets(wielder);
		attack(wielder._currentStrength, wielder);
	}

	private bool IsValidTarget(EnemyTemplate enemy, CharacterTemplate wielder)
	{
		return IsInstanceValid(enemy) && !enemy.IsQueuedForDeletion() &&
			enemy.Alive && enemy.MyTeam != wielder.MyTeam &&
			_targetArea.GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition) <=
				Range * Range;
	}

	private void UpdateTargets(CharacterTemplate wielder)
	{
		// Keep existing connections until the enemy dies or moves out of range.
		_targets.RemoveAll(enemy => !IsValidTarget(enemy, wielder));
		int limit = Mathf.Max(1, MaxTargets);
		while (_targets.Count > limit)
			_targets.RemoveAt(_targets.Count - 1);

		var candidates = _targetArea.GetOverlappingBodies();
		while (_targets.Count < limit)
		{
			EnemyTemplate nearest = null;
			float bestDistance = float.PositiveInfinity;
			foreach (Node2D body in candidates)
			{
				if (body is not EnemyTemplate enemy ||
					!IsValidTarget(enemy, wielder) || _targets.Contains(enemy))
					continue;

				float distance = _targetArea.GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);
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
		if (_tickTimer == null || !_tickTimer.IsStopped() ||
			!IsInstanceValid(wielder) || !wielder.Alive || _targets.Count == 0)
			return;
		AttackSFX?.Play();

		// Continuous visuals, timed damage. Strength follows the other weapons.
		_tickTimer.Start(Mathf.Max(0.05f, AttackDuration));
		int damage = Mathf.Max(0, Damage + damageBonus / 10);
		int healing = 0;

		foreach (EnemyTemplate enemy in _targets)
		{
			if (!IsValidTarget(enemy, wielder))
				continue;

			int before = Mathf.Max(0, enemy._currentHealth);
			if (!enemy.TakeDamage(damage, MyAttackType, wielder))
				continue;

			// Clamp overkill and account for resistance/weakness via actual HP loss.
			int after = IsInstanceValid(enemy) ? Mathf.Max(0, enemy._currentHealth) : 0;
			int drainedHealth = Mathf.Clamp(before - after, 0, before);
			// Each connection heals a fixed amount, capped by actual health drained.
			healing += Mathf.Min(drainedHealth, Mathf.Max(0, HealingPerTarget));
		}

		if (wielder is PlayerCharacter player && player.Alive && healing > 0)
			player.heal(healing);
	}

	public override void _Process(double delta)
	{
		if (_beams.Count == 0)
			return;

		CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;
		if (!IsInstanceValid(wielder) || !wielder.Alive)
		{
			ClearBeams();
			return;
		}

		// Clone the configured Line2D only when more connections are needed.
		while (_beams.Count < _targets.Count)
		{
			var beam = (Line2D)_beams[0].Duplicate(0);
			beam.Name = $"Beam{_beams.Count + 1}";
			AddChild(beam);
			_beams.Add(beam);
		}

		IsAttacking = false;
		for (int i = 0; i < _beams.Count; i++)
		{
			Line2D beam = _beams[i];
			beam.ClearPoints();
			if (i >= _targets.Count || !IsValidTarget(_targets[i], wielder))
				continue;

			beam.AddPoint(beam.ToLocal(_targetArea.GlobalPosition));
			beam.AddPoint(beam.ToLocal(_targets[i].GlobalPosition));
			IsAttacking = true;
		}
	}

	private void UpdateRadius()
	{
		// Compensate for uniform scene scaling to keep Range in world units.
		float scale = _targetArea.GlobalTransform.X.Length();
		_targetCircle.Radius = Mathf.Max(0.01f, Range) / Mathf.Max(0.001f, scale);
	}

	private void ClearBeams()
	{
		foreach (Line2D beam in _beams)
			beam.ClearPoints();
		IsAttacking = false;
	}

	public override bool LevelUp()
	{
		if (!CanLevelUp)
			return false;

		WeaponLevel++;
		switch (WeaponLevel)
		{
			case 2:
			case 4:
			case 6:
			case 8:
				MaxTargets++;
				Damage += Damage;
				break;
			case 3:
			case 7:
				Range *= RangeMultiplier;
				if (_targetCircle != null)
					UpdateRadius();
				break;
			case 5:
				Damage++;
				HealingPerTarget++;
				break;
		}
		return true;
	}

	public override void attackFinished() { }
	public override void updateFaceDirection(FacingDirection facingDirection) { }
}
