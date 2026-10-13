using Godot;
using System;

public partial class GameOver : Control
{
    [Export] public Button MenuButton;
    [Export] public Button Quit;
    
    public override void _Ready()
    {
        base._Ready();
        MenuButton.Pressed += startMenu;
        Quit.Pressed += quit;
    }

    public void startMenu()
    {
        GetTree().ChangeSceneToFile("res://scenes/start-menu.tscn");
    }

    public void quit()
    {
        GetTree().Quit();
    }
}
