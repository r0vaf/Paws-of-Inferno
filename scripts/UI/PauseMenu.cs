using Godot;
using System;

public partial class PauseMenu : Control
{
    [Export] public Button ResumeButton;
    [Export] public Button SettingsButton;
    [Export] public Button MenuButton;
    [Export] public Button ExitButton;
    [Export] public Settings settings;

    public InGameUi ParentUI;
    public override void _Ready()
    {
        ResumeButton.Pressed += resumeGame;
        MenuButton.Pressed += startMenu;
        SettingsButton.Pressed += Settings;
        ExitButton.Pressed += Exit;
    }
    
    public void startMenu()
    {
        GetTree().ChangeSceneToFile("res://scenes/start-menu.tscn");
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("pause") && !(ParentUI?.PreventPause ?? false))
        {
            GD.Print("pause");
            if (GetTree().Paused)
            {
                resumeGame();
            }
            else
            {
                pauseGame();
            }
        }
    }

    public void resumeGame()
    {

        Visible = false;
        GetTree().Paused = false;
    }
    
    void Settings()
    {
        settings.Visible = true;
    }

    void Exit()
    {
        GetTree().Quit();
    }
    
    public void pauseGame()
    {
        GD.Print("pausing");
        GetTree().Paused = true;
        Visible = true;
    }
}
