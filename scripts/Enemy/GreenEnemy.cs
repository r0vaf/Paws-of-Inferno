using Godot;
using System;
using PawsofInferno.scripts;

public partial class GreenEnemy : GenericEnemy
{
    // public override void _Ready()
    // {
    //     
    // }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        // if (isPlayerVisible())
        // {
        //     //GD.Print("Player is visible - GREEN ENEMY");
        // }
        // else
        // {
        //     //GD.Print("Cannot see the player - GREEN ENEMY");
        // }
    }
}
