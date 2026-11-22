namespace PawsofInferno.scripts;

using Godot;

public abstract partial class ProjectileTemplate : Area2D
{
    public CharacterTemplate Shooter { get; set; }
    public int Damage { get; set; }
    public AttackType DamageType { get; set; }
    public Vector2 Velocity { get; set; }
    public float LifeTime { get; set; } = 3f;

    private bool _hasHit;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;

        var lifetimeTimer = new Timer { OneShot = true };
        AddChild(lifetimeTimer);
        lifetimeTimer.Timeout += QueueFree;
        lifetimeTimer.Start(LifeTime);
    }

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += Velocity * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_hasHit || !IsInstanceValid(Shooter) ||
            body == Shooter || body is not IDamageable target)
        {
            return;
        }

        if (body is CharacterTemplate character && character.MyTeam == Shooter.MyTeam)
            return;

        // Several bodies can enter during the same physics tick.
        _hasHit = true;
        OnHit(target);
    }

    protected virtual void OnHit(IDamageable target)
    {
        target.TakeDamage(Damage, DamageType, Shooter);
        QueueFree();
    }
}