using Godot;
using System;
using PawsofInferno.scripts;
namespace PawsofInferno.scripts;

public abstract partial class BaseLevel : Node2D
{
    [Export] public PlayerLevelCharacter Player;
    [Export] public GameOver EndScreen;

    public override void _Ready()
    {
        Player.onDied += showEndScreen;
    }

    public void showEndScreen()
    {
        GD.Print("Showing end screen");
        EndScreen.Visible = true;
        GetTree().Paused = true;
    }
    
}
