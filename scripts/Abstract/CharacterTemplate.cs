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
    //UI needs to access information about player - Anna
    // Character Stats
    [ExportGroup ("Stats")]
    [Export] public int BaseHealth{ get; protected set; }
    public int _currentMaxHealth { get; protected set; }
    public int _currentHealth { get; protected set; }

    [Export] public int BaseStrength{ get; protected set; }
    public int _currentStrength { get; protected set; }

    [Export] public int BaseMovementSpeed{ get; protected set; }
    public float _currentMovementSpeed{ get; protected set; }
    [Export] public float XPValue;
    

    // Character attributes
    public FacingDirection CurrentDirection;
    
    public bool Alive = true;
    public Action onDied;
    public Action<CharacterTemplate> onKilledOtherCharacter;

    public Team MyTeam;

    public abstract bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null);

    public abstract void RegisterKill(CharacterTemplate other);
}