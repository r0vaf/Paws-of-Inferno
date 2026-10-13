using Godot;
using System;

public partial class Settings : Control
{
    [Export] public HSlider VolumeSlider;

    public override void _Ready()
    {
        
    }

    // public double Volume()
    // {
    //     return Convert.ToDouble(VolumeSlider.Value);
    // }
}

