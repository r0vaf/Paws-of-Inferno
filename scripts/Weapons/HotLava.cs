namespace PawsofInferno.scripts;

using Godot;

public partial class HotLava : WeaponTemplate
{
	[ExportGroup("Stat Increases")]
	[Export] private float SizeMultiplier = 1.15f;
	[Export] private int DamageIncrease = 5;

	private Area2D _damageArea;
	private CircleShape2D _circle;
	private ParticleProcessMaterial _particleMaterial;
	private Node2D _lavaFill;
	private double _secondsUntilTick;

	public override bool CanLevelUp => Level < MaxWeaponLevel;

	public override void _Ready()
	{
		_damageArea = GetNode<Area2D>("Area2D");

		var hitbox = _damageArea.GetNode<CollisionShape2D>("CollisionShape2D");
		_circle = (CircleShape2D)hitbox.Shape.Duplicate();
		hitbox.Shape = _circle;
		_lavaFill = hitbox.GetNode<Node2D>("LavaFill");

		var particles = _damageArea.GetNode<GpuParticles2D>("GPUParticles2D");
		_particleMaterial = (ParticleProcessMaterial)particles.ProcessMaterial.Duplicate();
		particles.ProcessMaterial = _particleMaterial;

		UpdateRadius();
		_secondsUntilTick = AttackDuration;
	}

	public override void _PhysicsProcess(double delta)
	{
		CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;
		if (!IsInstanceValid(wielder) || !wielder.Alive)
			return;

		_secondsUntilTick -= delta;
		attack(wielder._currentStrength, wielder);
	}

	public override void attack(int damageBonus, CharacterTemplate wielder)
	{
		if (_secondsUntilTick > 0 || !IsInstanceValid(wielder) || !wielder.Alive)
			return;

		_secondsUntilTick += AttackDuration;
		int tickDamage = Damage + (damageBonus / 10);

		foreach (Node2D body in _damageArea.GetOverlappingBodies())
		{
			if (IsInstanceValid(body) && body is EnemyTemplate enemy && enemy.Alive)
				enemy.TakeDamage(tickDamage, AttackType.MAGIC, wielder);
		}
	}

	public override bool LevelUp()
	{
		if (!CanLevelUp)
			return false;

		WeaponLevel++;
		Damage += DamageIncrease;

		switch (WeaponLevel)
		{
			case 2:
			case 4:
			case 6:
			case 8:
				Range *= SizeMultiplier;
				UpdateRadius();
				break;

			case 5:
				AttackDuration /= 1.5f;
				_secondsUntilTick /= 1.5;
				break;
		}

		return true;
	}

	private void UpdateRadius()
	{
		_circle.Radius = Range;
		_particleMaterial.EmissionSphereRadius = Range;
		_lavaFill.QueueRedraw();

		GD.Print(
		$"LAVA | Level {Level} | Range {Range} | " +
		$"Hitbox {_circle.Radius} | Fill {_lavaFill.GetPath()}");
	}

	public override void attackFinished() { }

	public override void updateFaceDirection(FacingDirection facingDirection) { }
}
