using System.Collections.Generic;
using Godot;

namespace PawsofInferno.scripts.Weapons;

public partial class Gun1 : WeaponTemplate
{
    [Export] private PackedScene Bullet;
    [Export] private Area2D TriggerArea;
    [Export] private Node2D BulletOrigin;
    [Export] private float TriggerRadius;
    [Export] private float LifetimeBullet;
    [Export] private float BulletSpeed;
    private Node2D _target;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        
        attack(0,Wielder);
    }

    private Timer DurationTimer = new(){OneShot = true};
    private int _damageBonus;
    public override void _Ready()
    {
        AddChild(DurationTimer);
        DurationTimer.Timeout += attackFinished;

        if (TriggerArea.GetNode<CollisionShape2D>("CollisionShape2D").Shape is CircleShape2D circle)
            circle.Radius = TriggerRadius;

        base._Ready();
    }
    
    public override void attack(int damageBonus, CharacterTemplate weilder)
    {
        if(IsAttacking) return;
        _target = findTarget();
        if (_target == null) return;
        
        var b = Bullet.Instantiate() as Bullet;
        b.LifeTime = LifetimeBullet;
        b.Shooter = weilder;
        b.Damage = Damage;
        b.Velocity = (_target.GlobalPosition - GlobalPosition).Normalized();
        b.Velocity *= BulletSpeed;
        GetTree().GetRoot().AddChild(b);
        b.GlobalPosition = BulletOrigin.GlobalPosition;
        
        
        DurationTimer.Start(AttackDuration);
        IsAttacking = true;
        _damageBonus = damageBonus;
        Wielder = weilder;
    }

    private Node2D findTarget()
    {
        float closestDistance = float.MaxValue;
        Node2D closestNode = null;
        foreach (Node2D body in TriggerArea.GetOverlappingBodies())
        {
            float distance = GlobalPosition.DistanceTo(body.GlobalPosition);
            if ((distance <  closestDistance) && body != Wielder)
            {
                closestDistance = distance;
                closestNode = body;
            }
        }
        return closestNode;
    }
    public override void attackFinished()
    {
        IsAttacking = false;
    }
    
    public override void updateFaceDirection(FacingDirection facingDirection)
    { }
}