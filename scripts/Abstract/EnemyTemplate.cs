namespace PawsofInferno.scripts;

using System;
using Godot;

public abstract partial class EnemyTemplate : CharacterTemplate {

    // ENEMY ATTRIBUTES
    [ExportGroup("Enemy Attributes")]
    [Export] public AttackType enemyType;
    [Export] public AttackType enemyDamage;
    [Export] public AttackType enemyWeakness;
    [Export] public AttackType enemyResistance;
    [Export] public float XPValue = 5.0f; // Default XP value for killing this enemy
    // ENEMY BEHAVIOR
    protected enum State {ROAMING, FOLLOWING, ATTACKING, FLEEING, HEALING}
    protected State _currentState;
    protected FacingDirection _currentFacingDirection;

    [Export] protected int reloadTime;
	[Export] protected double attackRange;
    protected bool _attacking;

    public abstract Vector2 followTarget(double delta, Node2D target);
    public abstract void attack();
    public abstract void attackDone();
    public abstract void killEnemy(CharacterTemplate attacker = null);

    public void multiplyBaseHealth(float multiplier)
    {
        BaseHealth = (int) (BaseHealth * multiplier);
    }

    public void multiplyBaseDamage(float multiplier)
    {
        BaseStrength = (int) (BaseStrength * multiplier);
    }

    public void multiplyXPValue(float multiplier)
    {
        XPValue *= multiplier;
    }
    
}