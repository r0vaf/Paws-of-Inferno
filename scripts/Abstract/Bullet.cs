using System.Collections.Generic;
using Godot;

namespace PawsofInferno.scripts;

public partial class Bullet : Area2D
{
    public Weapon MyWeapon  { get; set; }
    private List<Node2D> _attackedBodies = new List<Node2D>();
    private Timer LifetimeTimer = new(){OneShot = true};
    public float LifeTime {get; set;}
    public Vector2 Velocity { get; set; }

    public override void _Ready()
    {
        base._Ready();
        AddChild(LifetimeTimer);
        LifetimeTimer.Start(LifeTime);
        LifetimeTimer.Timeout += QueueFree;
    }
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        Position += Velocity * (float)delta;
        foreach( Node2D body in GetOverlappingBodies())
        {
            if (body != this && !_attackedBodies.Contains(body) && (body is IDamageable e) && body != MyWeapon.Wielder)
            {
                GD.Print($"ATTACKED {e} - BULLET");
                e.TakeDamage(MyWeapon.Damage, AttackType.ARROW);
                _attackedBodies.Add(body);
                QueueFree();
                break;
            }
        }
    }
}