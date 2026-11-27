using Godot;
using PawsofInferno.scripts;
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
        GetTree().ChangeSceneToFile(BaseLevel.TUTORIALSOURCE);
    }

    void Easy()
    {
        GetTree().ChangeSceneToFile(BaseLevel.EASYRESOURCE);
    }

    void Normal()
    {
        GetTree().ChangeSceneToFile(BaseLevel.NORMALRESOURCE);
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
