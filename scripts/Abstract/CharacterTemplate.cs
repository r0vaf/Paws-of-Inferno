namespace PawsofInferno.scripts;

using System;
using Godot;

public interface IDamageable
{ public bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null); }

public abstract partial class CharacterTemplate : CharacterBody2D, IDamageable {

    // Descriptors
    [ExportGroup ("Descriptors")]
    [Export] public string EntityName;
    [Export] protected string Description;
    
    // Character Stats
    [ExportGroup ("Stats")]
    [Export] protected int BaseHealth;
    protected int _currentMaxHealth;
    protected int _currentHealth;

    [Export] protected int BaseStrength;
    protected int _currentStrength;

    [Export] protected int BaseMovementSpeed;
    protected float _currentMovementSpeed;

    // Character attributes
    public FacingDirection CurrentDirection;
    
    public bool Alive = true;
    public Action onDied;
    public Action<CharacterTemplate> onKilledOtherCharacter;

    public Team MyTeam;

    public abstract bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null);

    public abstract void RegisterKill(CharacterTemplate other);
}