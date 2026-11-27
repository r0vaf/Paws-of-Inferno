using Godot;
using PawsofInferno.scripts;

public abstract partial class WeaponTemplate : Node2D
{
    [ExportGroup("Settings")]

    [ExportSubgroup("WeaponDetails")]
    [Export] public string WeaponName { get; protected set; }
    [Export] public string Description { get; protected set; }
    [Export] public bool CanBeStartingWeapon { get; protected set; } = true;

    [ExportSubgroup("CombatSettings")]
    [Export] public float AttackDuration { get; protected set; }
    [Export] public int Damage { get; protected set; }
    [Export] public float Range { get; protected set; }
    [Export] public float StrengthMultiplier { get; protected set; } = 1.0f;
    [Export] public AttackType MyAttackType { get; protected set; }

    [ExportGroup("Imports")]

    [ExportSubgroup("Owner")]
    [Export] public CharacterTemplate Wielder { get; protected internal set; }

    [ExportSubgroup("Icons")]
    [Export] public Sprite2D PrimaryIcon { get; private set; }
    [Export] public Sprite2D SecondaryIcon { get; private set; }

    public bool IsAttacking { get; protected set; }

    protected int WeaponLevel = 1;

    public int Level => WeaponLevel;
    public const int MaxWeaponLevel = 10;

    public virtual bool CanLevelUp => false;
    public virtual bool LevelUp() => false;

    // damageBonus receives the wielder's current Strength.
    public abstract void attack(int damageBonus, CharacterTemplate wielder);

    public abstract void attackFinished();

    public abstract void updateFaceDirection(FacingDirection facingDirection);
}