namespace PawsofInferno.scripts;

public partial class Bullet : ProjectileTemplate
{
	public override void _Ready()
	{
		DamageType = AttackType.ARROW;
		GlobalRotation = Velocity.Angle();
		base._Ready();
	}
}
