namespace PawsofInferno.scripts;

using System;
using Godot;

public abstract partial class CharacterTemplate : CharacterBody2D {

    // Descriptors
    [ExportGroup ("Descriptors")]
    [Export] protected string EntityName { get; protected set; }
    [Export] protected string Description { get; protected set; }
    
    // Character Stats
    [ExportGroup ("Stats")]
    [Export] protected int BaseHealth;
    private int _currentMaxHealth;
    private int _currentHealth;

    [Export] protected int BaseStrength;
    private int _currentStrength;

    [Export] protected int BaseMovementSpeed;
    private float _currentMovementSpeed;

    // Character attributes
    public FacingDirection CurrentDirection { get; protected set; }
    
    public bool Alive { get; protected set; } = true;
    public Action onDied;
    public Action<CharacterTemplate> onKilledOtherCharacter;

    public abstract void RegisterKill(CharacterTemplate other);
    public abstract bool TakeDamage(int damage, AttackType type, CharacterTemplate attacker = null);
}