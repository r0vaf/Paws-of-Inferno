namespace PawsofInferno.scripts;

using Godot;

public partial class GameSettings : Node
{
    public float MusicVolume { get; private set; } = 0.5f;
    public float SfxVolume { get; private set; } = 0.5f;

    public override void _Ready()
    {
        SetMusicVolume(MusicVolume);
        SetSfxVolume(SfxVolume);
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp(value, 0f, 1f);
        ApplyVolume("Music", MusicVolume);
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp(value, 0f, 1f);
        ApplyVolume("SFX", SfxVolume);
    }

    private void ApplyVolume(string busName, float volume)
    {
        int bus = AudioServer.GetBusIndex(busName);
        if (bus < 0)
        {
            GD.PushWarning($"Audio bus '{busName}' was not found.");
            return;
        }

        AudioServer.SetBusMute(bus, volume <= 0f);
        AudioServer.SetBusVolumeDb(
            bus, Mathf.LinearToDb(Mathf.Max(volume, 0.0001f)));
    }
}