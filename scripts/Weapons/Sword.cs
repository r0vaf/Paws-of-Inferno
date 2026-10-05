using System.Collections.Generic;
using Godot;

namespace PawsofInferno.scripts.Weapons;

public partial class Sword : Weapon
{
    [Export] public Area2D AttackRegion;
    private List<Node2D> _attackedBodies = new List<Node2D>();
    
    public override void attack(int damageBonus, Node2D weilder)
    {
        //GD.Print("Attacking Test Passed");
        foreach( Node2D body in AttackRegion.GetOverlappingBodies())
        {
            //GD.Print("Body");
            if (body != this && !_attackedBodies.Contains(body) && (body is IDamageable e) && body != weilder)
            {
                GD.Print($"ATTACKED {e} - PLAYER");
                e.TakeDamage(Damage + damageBonus, AttackType.SWORD);
                _attackedBodies.Add(body);
            }
        }
    }

    public override void attackFinished()
    {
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