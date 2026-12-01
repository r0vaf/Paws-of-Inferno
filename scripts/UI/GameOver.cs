using Godot;
using System;

public partial class GameOver : Control
{
    [Export] public Button MenuButton;
    [Export] public Button Quit;
    [Export] public Button TryAgain;
    [Export] public AudioStreamPlayer GameOverSound;

    public override void _Ready()
    {
        base._Ready();
        MenuButton.Pressed += startMenu;
        Quit.Pressed += quit;
        TryAgain.Pressed += tryagain;
    }

    public void startMenu()
    {
        GetTree().ChangeSceneToFile("res://scenes/start-menu.tscn");
    }

    public void fadeIn()
    {
        Show();
        GameOverSound.Play();
        Modulate = new Color(1, 1, 1, 0);
        CreateTween().TweenProperty(this, "modulate:a", 1f, 0.5f);
    }

    public void quit()
    {
        GetTree().Quit();
    }

    public void tryagain()
    {
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
    }

}
