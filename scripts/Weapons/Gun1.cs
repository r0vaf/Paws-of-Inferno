using System.Collections.Generic;
using Godot;

namespace PawsofInferno.scripts.Weapons;

public partial class Gun1 : Weapon
{
    [Export] private PackedScene Bullet;
    [Export] private Area2D TriggerArea;
    [Export] private float lifetimeBullet;
    [Export] private Node2D BulletOrigin;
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
        base._Ready();
    }
    
    public override void attack(int damageBonus, Node2D weilder)
    {
        if(IsAttacking) return;
        _target = findTarget();
        if (_target == null) return;
        
        var b = Bullet.Instantiate() as Bullet;
        GetTree().GetRoot().AddChild(b);
        b.LifeTime = lifetimeBullet;
        b.GlobalPosition = BulletOrigin.GlobalPosition;
        b.MyWeapon =  this;
        b.Velocity = (_target.GlobalPosition - GlobalPosition).Normalized();
        b.Velocity *= 300;
        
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