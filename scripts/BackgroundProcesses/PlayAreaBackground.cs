namespace PawsofInferno.scripts;

using Godot;

public partial class PlayAreaBackground : Node2D
{
    public float Radius { get; set; }
    public Color GroundColor { get; set; }

    public override void _Draw()
    {
        // This child sits beneath props, characters, weapons, and puzzle visuals.
        DrawCircle(Vector2.Zero, Mathf.Max(0f, Radius), GroundColor);
    }
}
