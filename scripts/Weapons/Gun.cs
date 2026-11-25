namespace PawsofInferno.scripts;

using Godot;

public partial class Gun : WeaponTemplate
{
    [ExportGroup("Projectile Settings")]
    [Export] private PackedScene BulletScene;
    [Export] private float BulletSpeed = 600f;
    [Export] private float BulletLifetime = 3f;

    [ExportGroup("Stat Increases")]
    [Export] private int DamageIncrease = 1;

    [ExportGroup("Imports")]
    [Export] private AudioStreamPlayer AttackSFX;

    private Area2D _primaryArea;
    private Area2D _secondaryArea;
    private Marker2D _primaryMuzzle;
    private Marker2D _secondaryMuzzle;
    private Timer _cooldown;

    public override bool CanLevelUp => Level < MaxWeaponLevel;

    public override void _Ready()
    {
        _primaryArea = PrimaryIcon.GetNode<Area2D>("TargetArea");
        _secondaryArea = SecondaryIcon.GetNode<Area2D>("TargetArea");
        _primaryMuzzle = PrimaryIcon.GetNode<Marker2D>("Muzzle");
        _secondaryMuzzle = SecondaryIcon.GetNode<Marker2D>("Muzzle");

        _cooldown = GetNode<Timer>("Cooldown");
        _cooldown.OneShot = true;
        _cooldown.Timeout += attackFinished;

        ConfigureTargetArea(_primaryArea);
        ConfigureTargetArea(_secondaryArea);
        SecondaryIcon.Visible = Level >= 5;
    }

    private void ConfigureTargetArea(Area2D area)
    {
        var hitbox = area.GetNode<CollisionShape2D>("CollisionShape2D");
        var circle = (CircleShape2D)hitbox.Shape.Duplicate();

        // Compensate for the icon's uniform scale.
        // Range stays measured in world units.
        circle.Radius = Range / area.GlobalTransform.X.Length();
        hitbox.Shape = circle;
    }

    public override void _Process(double delta)
    {
        CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;
        if (!IsInstanceValid(wielder) || !wielder.Alive)
            return;

        AimGun(PrimaryIcon, FindTarget(_primaryArea));

        if (Level >= 5)
            AimGun(SecondaryIcon, FindTarget(_secondaryArea));
    }

    public override void _PhysicsProcess(double delta)
    {
        CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;

        if (IsInstanceValid(wielder) && wielder.Alive)
            attack(wielder._currentStrength, wielder);
    }

    private EnemyTemplate FindTarget(Area2D area)
    {
        EnemyTemplate nearest = null;
        float bestDistanceSquared = Range * Range;

        foreach (Node2D body in area.GetOverlappingBodies())
        {
            if (!IsInstanceValid(body) ||
                body is not EnemyTemplate enemy || !enemy.Alive)
                continue;

            float distanceSquared =
                area.GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);

            if (distanceSquared <= bestDistanceSquared)
            {
                nearest = enemy;
                bestDistanceSquared = distanceSquared;
            }
        }

        return nearest;
    }

    private static void AimGun(Sprite2D icon, EnemyTemplate target)
    {
        if (!IsInstanceValid(target))
            return;

        float angle = (target.GlobalPosition - icon.GlobalPosition).Angle();
        icon.GlobalRotation = angle - Mathf.Pi / 2f;
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (IsAttacking || BulletScene == null ||
            !IsInstanceValid(wielder) || !wielder.Alive)
            return;

        EnemyTemplate first = FindTarget(_primaryArea);
        EnemyTemplate second = Level >= 5
            ? FindTarget(_secondaryArea)
            : null;

        if (first == null && second == null)
            return;

        IsAttacking = true;
        _cooldown.Start(Mathf.Max(0.1f, AttackDuration));

        int shotDamage = Damage + damageBonus / 10;
        AttackSFX?.Play();
        FireGun(PrimaryIcon, _primaryMuzzle, first, shotDamage, wielder);

        if (Level >= 5)
            FireGun(SecondaryIcon, _secondaryMuzzle, second, shotDamage, wielder);
    }

    private void FireGun(
        Sprite2D icon, Marker2D muzzle, EnemyTemplate target,
        int damage, CharacterTemplate wielder)
    {
        if (!IsInstanceValid(target) || !target.Alive)
            return;

        AimGun(icon, target);

        Vector2 position = muzzle.GlobalPosition;
        Vector2 direction =
            (target.GlobalPosition - position).Normalized();

        var bullet = BulletScene.Instantiate<ProjectileTemplate>();
        bullet.Shooter = wielder;
        bullet.Damage = damage;
        bullet.LifeTime = BulletLifetime;
        bullet.Velocity = direction * BulletSpeed;

        var level = (Node2D)GetTree().CurrentScene;
        bullet.Position = level.ToLocal(position);
        level.AddChild(bullet);
        bullet.GlobalRotation = direction.Angle();
    }

    public override bool LevelUp()
    {
        if (!CanLevelUp)
            return false;

        WeaponLevel++;
        Damage += DamageIncrease;

        switch (WeaponLevel)
        {
            case 5:
                SecondaryIcon.Show();
                break;
        }

        return true;
    }

    public override void attackFinished() => IsAttacking = false;

    public override void updateFaceDirection(FacingDirection facingDirection) { }
}