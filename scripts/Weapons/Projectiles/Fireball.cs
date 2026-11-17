namespace PawsofInferno.scripts;

public partial class Fireball : ProjectileTemplate
{
    public override void _Ready()
    {
        DamageType = AttackType.MAGIC;
        GlobalRotation = Velocity.Angle();
        base._Ready();
    }
}