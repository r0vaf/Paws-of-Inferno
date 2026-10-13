using Godot;
using System;

public partial class Settings : Control
{
    [Export] public HSlider VolumeSlider;

    [Export] public Button BackButton;
    
    public override void _Ready()
    {
        base._Ready();
        BackButton.Pressed += changeVisibility;
    }

    public void changeVisibility()
    {
        Visible = false;
    }
    
}

