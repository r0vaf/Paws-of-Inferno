using Godot;
using System;

public partial class PauseMenu : Control
{
    [Export] public Button ResumeButton;
    [Export] public Button SettingsButton;
    [Export] public Button MenuButton;
    [Export] public Button ExitButton;
    [Export] public Settings settings;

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
}
