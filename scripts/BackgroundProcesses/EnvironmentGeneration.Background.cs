namespace PawsofInferno.scripts;

using Godot;

public partial class EnvironmentGeneration
{
    [ExportGroup("Play Area Background")]
    [Export] private Color _playAreaColor = new(0.5781503f, 0.6601592f, 0.40876466f, 1f);
    [Export] private Color _outsideAreaColor = new(0.65f, 0.10f, 0.08f, 1f);

    private void CreatePlayAreaBackground()
    {
        // Draw the ground at this generator's origin, using its generation radius.
        var ground = new PlayAreaBackground
        {
            Name = "PlayAreaBackground",
            Radius = playAreaRadius,
            GroundColor = _playAreaColor,
            ZAsRelative = false,
            ZIndex = -4096
        };
        AddChild(ground);

        // A screen-sized layer behind the world covers the area outside the circle.
        // It belongs to this scene, so leaving the level also removes the red fill.
        var backdropLayer = new CanvasLayer { Name = "OutsideAreaBackground", Layer = -100 };
        ground.AddChild(backdropLayer);
        var backdrop = new ColorRect
        {
            Name = "RedBackground",
            Color = _outsideAreaColor,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        backdropLayer.AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }
}
