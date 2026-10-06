using System.Collections.Generic;
using Godot;

namespace PawsofInferno.scripts.Weapons;

public partial class Sword : Weapon
{
    [Export] public Area2D AttackRegion;
    private List<Node2D> _attackedBodies = new List<Node2D>();


    private Timer DurationTimer = new(){OneShot = true};
    public override void _Ready()
    {
        AddChild(DurationTimer);
        DurationTimer.Timeout += attackFinished;
        base._Ready();
    }


    private int _damageBonus;
    public override void attack(int damageBonus, LevelCharacter weilder)
    {
        if(IsAttacking) return;
        
        DurationTimer.Start(AttackDuration);
        IsAttacking = true;
        //GD.Print("Attacking Test Passed");
        _damageBonus = damageBonus;
        Wielder = weilder;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (IsAttacking)
        {
            foreach( Node2D body in AttackRegion.GetOverlappingBodies())
            {
                //GD.Print("Body");
                
                if ((body != this && !_attackedBodies.Contains(body))  // if the body is not us and is not attacked before
                    && (body is IDamageable e && body != Wielder) // and bosy is damageable and body is not the wielder of the weapon
                    && (body is not LevelCharacter l || Wielder.MyTeam != l.MyTeam)) // and either body is not levelCharacter or is not on my team
                // Only then will the damage be dealt
                 {
                    GD.Print($"ATTACKED {e} - SWORD");
                    e.TakeDamage(Damage + _damageBonus, AttackType.SWORD);
                    _attackedBodies.Add(body);
                }
            }
        }
    }

    public override void attackFinished()
    {
        IsAttacking = false;
        _attackedBodies.Clear();
    }

    private Vector2 _AttackRegionOffset;
    public override void updateFaceDirection(FacingDirection facingDirection)
    {
        var x = _AttackRegionOffset.X;
        var y = _AttackRegionOffset.Y;

        switch (facingDirection)
        {
            case FacingDirection.LEFT:
                AttackRegion.Position = new Vector2(-x, y);
                break;
            case FacingDirection.RIGHT:
                AttackRegion.Position = new Vector2(x, y);
                break;
            case FacingDirection.UP:
                AttackRegion.Position = new Vector2(y, -x);
                break;
            case FacingDirection.DOWN:
                AttackRegion.Position = new Vector2(-y, x);
                break;
        }
    }
}