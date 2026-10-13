using Godot;
using System;

public partial class InGameUi : Control
{
    [Export] public Button PauseButton;
    [Export] public PauseMenu pauseMenu;

    public override void _Ready()
    {
        PauseButton.Pressed += pauseGame;
    }

    public void pauseGame()
    {
        GetTree().Paused = true;
        pauseMenu.Visible = true;
    }
}
