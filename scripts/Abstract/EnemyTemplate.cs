namespace PawsofInferno.scripts;

using System;
using Godot;

public abstract partial class EnemyTemplate : CharacterTemplate {

    // ENEMY ATTRIBUTES
    private enum EnemyType {Melee, Ranged}
    private enum EnemyDamage {Melee, Ranged, Magic}
    private enum EnemyWeakness {Melee, Ranged, Magic, None}
    private enum EnemyResistance {Melee, Ranged, Magic, None}

    [ExportGroup("Enemy Attributes")]
    [Export] public EnemyType EnemyType;
    [Export] public EnemyDamage EnemyDamage;
    [Export] public EnemyWeakness EnemyWeakness;
    [Export] public EnemyResistance EnemyResistance;

    // ENEMY BEHAVIOR
    private enum state {ROAMING, FOLLOWING, ATTACKING, FLEEING, HEALING}
    private state _currentState;

    public abstract bool isPlayerVisible(out PlayerLevelCharacter player);
    public abstract Vector2 followTarget();
    public abstract void attack(AttackType type);
    public abstract void attackDone();
    public abstract bool killEnemy();
}