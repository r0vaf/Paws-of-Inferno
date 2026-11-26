namespace PawsofInferno.scripts;

using Godot;

public partial class HotLava : WeaponTemplate
{
	[ExportGroup("Settings")]
	[Export] private bool DEBUG = false;

	[ExportSubgroup("StatIncreases")]
	[Export] private float SizeMultiplier = 1.15f;
	[Export] private int DamageIncrease = 5;

	[ExportGroup("Imports")]
	[Export] private Area2D _damageArea;
	[Export] private CollisionShape2D _collisionShape;
	[Export] private GpuParticles2D _particles;
	[Export] private Node2D _lavaFill;

	private CircleShape2D _circle;
	private ParticleProcessMaterial _particleMaterial;
	private double _secondsUntilTick;

	public override bool CanLevelUp => Level < MaxWeaponLevel;

	public override void _Ready()
	{
		Wielder ??= GetParent() as CharacterTemplate;

		if (_damageArea == null || _collisionShape == null ||
			_particles == null || _lavaFill == null ||
			_particles.ProcessMaterial is not ParticleProcessMaterial)
		{
			GD.PushError($"{Name}: assign the damage area, collision shape, particles and lava fill.");
			SetPhysicsProcess(false);
			return;
		}

		// Give each weapon its own collision shape and particle settings.
		_circle = new CircleShape2D();
		_collisionShape.Shape = _circle;

		_particleMaterial =
			(ParticleProcessMaterial)_particles.ProcessMaterial.Duplicate();
		_particles.ProcessMaterial = _particleMaterial;

		UpdateRadius();
		_secondsUntilTick = Mathf.Max(0.1f, AttackDuration);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!IsInstanceValid(Wielder) || !Wielder.Alive)
			return;

		_secondsUntilTick -= delta;
		attack(Wielder._currentStrength, Wielder);
	}

	public override void attack(int damageBonus, CharacterTemplate wielder)
	{
		if (_circle == null || _secondsUntilTick > 0 ||
			!IsInstanceValid(wielder) || !wielder.Alive)
		{
			return;
		}

		// Deal one tick, then wait for the next interval.
		_secondsUntilTick = Mathf.Max(0.1f, AttackDuration);

		int tickDamage = Mathf.Max(0, Mathf.RoundToInt(
			Damage + damageBonus * StrengthMultiplier));

		foreach (Node2D body in _damageArea.GetOverlappingBodies())
		{
			if (!IsInstanceValid(body) ||
				body is not EnemyTemplate enemy ||
				!enemy.Alive || enemy.IsQueuedForDeletion() ||
				enemy.MyTeam == wielder.MyTeam)
			{
				continue;
			}

			enemy.TakeDamage(tickDamage, MyAttackType, wielder);
		}
	}

	private void UpdateRadius()
	{
		// Compensate for uniform scaling to keep Range in world units.
		_circle.Radius =
			Range / _collisionShape.GlobalTransform.X.Length();

		_particleMaterial.EmissionSphereRadius =
			Range / _particles.GlobalTransform.X.Length();

		// LavaFill draws using the collision shape's radius.
        _lavaFill.QueueRedraw();

        if (DEBUG)
            GD.Print($"{WeaponName}: level {Level}, range {Range}, tick interval {AttackDuration:0.##}s.");
    }

    // Lava deals repeated damage without an attack animation.
    public override void attackFinished() { }

    public override void updateFaceDirection(FacingDirection facingDirection) { }
}
