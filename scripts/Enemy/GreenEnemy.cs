using Godot;
using System;
using PawsofInferno.scripts;

public partial class GreenEnemy : GenericEnemy
{
    public override void _Ready()
    {
        base._Ready();
        _baseDamage = 2;
        _reloadTime = 3;
        _attackType = AttackType.MAGIC;
    }
    
}
