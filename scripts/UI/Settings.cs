using Godot;
using PawsofInferno.scripts;

public partial class Settings : Control
{
    [Export] public HSlider MusicSlider;
    [Export] public HSlider SfxSlider;
    [Export] public Button BackButton;

    private GameSettings _settings;

    public override void _Ready()
    {
        _settings = GetNode<GameSettings>("/root/GameSettings");

        ConfigureSlider(MusicSlider);
        ConfigureSlider(SfxSlider);
        RefreshSliders();

        MusicSlider.ValueChanged += OnMusicVolumeChanged;
        SfxSlider.ValueChanged += OnSfxVolumeChanged;
        BackButton.Pressed += changeVisibility;
        VisibilityChanged += RefreshSliders;
    }

    private void ConfigureSlider(HSlider slider)
    {
        slider.MinValue = 0;
        slider.MaxValue = 1;
        slider.Step = 0.01;
    }

    private void RefreshSliders()
    {
        // Update the display without triggering ValueChanged.
        MusicSlider.SetValueNoSignal(_settings.MusicVolume);
        SfxSlider.SetValueNoSignal(_settings.SfxVolume);
    }

    private void OnMusicVolumeChanged(double value)
    {
        _settings.SetMusicVolume((float)value);
    }

    private void OnSfxVolumeChanged(double value)
    {
        _settings.SetSfxVolume((float)value);
    }

    public void changeVisibility()
    {
        Visible = false;
    }
}