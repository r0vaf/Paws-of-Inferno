using Godot;
using PawsofInferno.scripts;

public abstract partial class WeaponTemplate : Node2D {
    // Base attributes for all weapons: attack speed, damage, and range.
    // These are the fundamental characteristics that every weapon will have.
    //Godot Engine needs parameterless constructors,
    //Therefore we should be setting variables in engine
    [Export] public string WeaponName { get; protected set; }
    [Export] public string Description { get; protected set; }
    [Export] public float AttackDuration { get; protected set; }
    [Export] public int Damage { get; protected set; }
    [Export] public float Range { get; protected set; }
    public bool IsAttacking { get; protected set; }
    [Export] public CharacterTemplate Wielder {get; protected set;}
    [Export] public AttackType MyAttackType { get; protected set; }
    
    
    
    // Making abstract ensures that all specific weapon types must implement their own attack behavior.
    public abstract void attack(int damageBonus, CharacterTemplate weilder);
    
    //For when attacks need to do something specific at the end.
    public abstract void attackFinished();
    // Attack pattern will be implemented by the weapons themselves.
    
    public abstract void updateFaceDirection(FacingDirection facingDirection);
    
}
