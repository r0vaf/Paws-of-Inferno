using Godot;
using System;

public partial class StartMenu : Control
{
    [Export] public Button TutorialButton;
    [Export] public Button EasyButton;
    [Export] public Button NormalButton;
    [Export] public Button SettingsButton;
    [Export] public Button ExitButton;
    [Export] public Settings settings;

    public override void _Ready()
    {
        TutorialButton.Pressed += Tutorial;
        EasyButton.Pressed += Easy;
        NormalButton.Pressed += Normal;
        SettingsButton.Pressed += Settings;
        ExitButton.Pressed += Exit;
    }

    public override void _EnterTree()
    {
        GetTree().Paused = false;
    }

    void Tutorial()
    {
        GetTree().ChangeSceneToFile("res://scenes/Tutorial.tscn");
    }

    void Easy()
    {
        GetTree().ChangeSceneToFile("res://scenes/easy-difficulty.tscn");
    }

    void Normal()
    {
        GetTree().ChangeSceneToFile("res://scenes/normal-difficulty.tscn");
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
