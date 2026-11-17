namespace PawsofInferno.scripts;

public partial class Bullet : ProjectileTemplate
{
    public override void _Ready()
    {
        DamageType = AttackType.ARROW;
        base._Ready();
    }
}