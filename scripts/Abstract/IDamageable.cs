namespace PawsofInferno.scripts;

//Class exists so non character nodes can be damaged using existing logic
//eg: walls, chests, whatever
public interface IDamageable
{
    public bool TakeDamage(int damage, AttackType damageType, LevelCharacter attacker = null);
}