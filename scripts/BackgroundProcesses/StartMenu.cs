using Godot;
using System;

public partial class StartMenu : Control
{
    [Export] public Button TutorialButton;
    [Export] public Button EasyButton;
    [Export] public Button NormalButton;
    [Export] public Button SettingsButton;
    [Export] public Button ExitButton;

    public override void _Ready()
    {
        TutorialButton.Pressed += Tutorial;
        EasyButton.Pressed += Easy;
        NormalButton.Pressed += Normal;
        SettingsButton.Pressed += Settings;
        ExitButton.Pressed += Exit;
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
        GetTree().ChangeSceneToFile("res://scenes/Settings.tscn");
    }

    void Exit()
    {
        GetTree().Quit();
    }
}
