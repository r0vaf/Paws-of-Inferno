using System;
using Godot;

namespace PawsofInferno.scripts;

public abstract partial class LevelCharacter : CharacterBody2D, IDamageable {

    // Base attributes for all entities: health, movement speed, and position.
    [Export] public string EntityName { get; protected set; }
    [Export] public string Description { get; protected set; }
    [Export] public int CurrentHealth { get; protected set; }
    [Export] public int MaxHealth{ get; protected set; }
    [Export] public float MovementSpeed{ get; protected set; }
    [Export] public Team MyTeam{ get; protected set; }
    
    public FacingDirection CurrentDirection { get; protected set; }
    public bool Alive { get; protected set; } = true;
    public Action onDied;

    public Action<LevelCharacter> onKilledOtherCharacter;

    public virtual void RegisterKill(LevelCharacter other)
    {
        onKilledOtherCharacter?.Invoke(other);
    }
    

    public virtual bool TakeDamage(int damage, AttackType type, LevelCharacter attacker = null) {
        // If the entity is invincible, it cannot take damage.
        // Returns if entity has died as a result of this damage.
        if (CurrentHealth == -1) {return false;}

        // remove health and check if health is below zero.
        CurrentHealth -= damage;
        if (CurrentHealth <= 0) {CurrentHealth = 0; return true;}
        return false;
    }

    
}