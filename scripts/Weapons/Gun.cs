namespace PawsofInferno.scripts;

using Godot;

public partial class Gun : WeaponTemplate
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("ProjectileSettings")]
    [Export] private PackedScene BulletScene;
    [Export] private float BulletSpeed = 600f;
    [Export] private float BulletLifetime = 3f;

    [ExportSubgroup("StatIncreases")]
    [Export] private int DamageIncrease = 1;
    [Export] private float DecreaseAttackDuration = 0.25f;

    [ExportGroup("Imports")]

    [ExportSubgroup("PrimaryGun")]
    [Export] private Area2D _primaryArea;
    [Export] private CollisionShape2D _primaryShape;
    [Export] private Marker2D _primaryMuzzle;

    [ExportSubgroup("SecondaryGun")]
    [Export] private Area2D _secondaryArea;
    [Export] private CollisionShape2D _secondaryShape;
    [Export] private Marker2D _secondaryMuzzle;

    [ExportSubgroup("Attack")]
    [Export] private Timer _cooldown;
    [Export] private AudioStreamPlayer AttackSFX;

    public override bool CanLevelUp => Level < MaxWeaponLevel;

    public override void _Ready()
    {
        Wielder ??= GetParent() as CharacterTemplate;

        if (PrimaryIcon == null || SecondaryIcon == null ||
            _primaryArea == null || _secondaryArea == null ||
            _primaryShape == null || _secondaryShape == null ||
            _primaryMuzzle == null || _secondaryMuzzle == null ||
            _cooldown == null || BulletScene == null)
        {
            GD.PushError($"{Name}: assign the gun icons, targeting nodes, cooldown and bullet scene.");
            SetProcess(false);
            SetPhysicsProcess(false);
            return;
        }

        // Each gun needs its own shape so radius changes aren't shared.
        _primaryShape.Shape = new CircleShape2D();
        _secondaryShape.Shape = new CircleShape2D();
        UpdateTargetRanges();

        _cooldown.Stop();
        _cooldown.OneShot = true;
        _cooldown.Timeout += attackFinished;

        SecondaryIcon.Visible = Level >= 5;

        if (DEBUG)
            GD.Print($"{WeaponName}: ready, range {Range}, cooldown {AttackDuration}s.");
    }

    private void UpdateTargetRanges()
    {
        // Compensate for icon scaling so Range stays in world units.
        ((CircleShape2D)_primaryShape.Shape).Radius =
            Range / _primaryShape.GlobalTransform.X.Length();

        ((CircleShape2D)_secondaryShape.Shape).Radius =
            Range / _secondaryShape.GlobalTransform.X.Length();
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(Wielder) || !Wielder.Alive)
            return;

        AimGun(PrimaryIcon, FindTarget(_primaryArea));

        if (Level >= 5)
            AimGun(SecondaryIcon, FindTarget(_secondaryArea));
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsInstanceValid(Wielder) && Wielder.Alive)
            attack(Wielder._currentStrength, Wielder);
    }

    private EnemyTemplate FindTarget(Area2D area)
    {
        EnemyTemplate nearest = null;
        float nearestDistanceSquared = Range * Range;

        foreach (Node2D body in area.GetOverlappingBodies())
        {
            if (!IsInstanceValid(body) ||
                body is not EnemyTemplate enemy ||
                !enemy.Alive || enemy.IsQueuedForDeletion() ||
                enemy.MyTeam == Wielder.MyTeam)
            {
                continue;
            }

            float distanceSquared =
                area.GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);

            if (distanceSquared <= nearestDistanceSquared)
            {
                nearest = enemy;
                nearestDistanceSquared = distanceSquared;
            }
        }

        return nearest;
    }

    private static void AimGun(Sprite2D icon, EnemyTemplate target)
    {
        if (!IsInstanceValid(target))
            return;

        // The gun artwork points right at zero rotation.
        icon.GlobalRotation =
            (target.GlobalPosition - icon.GlobalPosition).Angle();
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (IsAttacking || _cooldown == null || BulletScene == null ||
            !IsInstanceValid(Wielder) ||
            !IsInstanceValid(wielder) || !wielder.Alive)
        {
            return;
        }

        EnemyTemplate first = FindTarget(_primaryArea);
        EnemyTemplate second = Level >= 5
            ? FindTarget(_secondaryArea)
            : null;

        if (first == null && second == null)
            return;

        int shotDamage = Mathf.Max(0, Mathf.RoundToInt(
            Damage + damageBonus * StrengthMultiplier));

        IsAttacking = true;
        _cooldown.Start(Mathf.Max(0.1f, AttackDuration));
        AttackSFX?.Play();

        FireGun(PrimaryIcon, _primaryMuzzle, first, shotDamage, wielder);

        if (Level >= 5)
            FireGun(SecondaryIcon, _secondaryMuzzle, second, shotDamage, wielder);
    }

    private void FireGun(
        Sprite2D icon, Marker2D muzzle, EnemyTemplate target,
        int damage, CharacterTemplate wielder)
    {
        if (!IsInstanceValid(target) ||
            !target.Alive || target.IsQueuedForDeletion())
        {
            return;
        }

        AimGun(icon, target);

        Vector2 position = muzzle.GlobalPosition;
        Vector2 direction =
            (target.GlobalPosition - position).Normalized();

        var bullet = BulletScene.Instantiate<ProjectileTemplate>();
        bullet.Shooter = wielder;
        bullet.Damage = damage;
        bullet.LifeTime = BulletLifetime;
        bullet.Velocity = direction * BulletSpeed;

        // Keep projectiles independent of the player's movement.
        Node level = GetTree().CurrentScene;
        bullet.TopLevel = true;
        bullet.Position = position;
        bullet.Rotation = direction.Angle();
        level.AddChild(bullet);

        // Apply the weapon's damage type after Bullet._Ready().
        bullet.DamageType = MyAttackType;
    }

    public override void attackFinished() => IsAttacking = false;

    // Guns aim at targets independently of the player's facing direction.
    public override void updateFaceDirection(FacingDirection facingDirection) { }
}