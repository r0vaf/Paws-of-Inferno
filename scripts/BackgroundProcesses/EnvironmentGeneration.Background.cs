namespace PawsofInferno.scripts;

using Godot;

public partial class EnvironmentGeneration
{
    [ExportGroup("Play Area Background")]
    [Export] private Color _playAreaColor =
        new(0.5781503f, 0.6601592f, 0.40876466f, 1f);

    [Export] private Color _outsideAreaColor =
        new(0.65f, 0.10f, 0.08f, 1f);

    [ExportSubgroup("Grass")]
    [Export] private Color _grassColor =
        new(0.28f, 0.40f, 0.27f);

    [Export] private Color _darkDotColor =
        new(0.20f, 0.18f, 0.26f);

    // Number of marks in each repeating 256 × 256 texture.
    [Export(PropertyHint.Range, "0,1000,1")]
    private int _grassCount = 100;

    [Export(PropertyHint.Range, "1,8,1")]
    private int _grassPixelSize = 2;

    [Export] private int _grassSeed = 1;

    private void CreatePlayAreaBackground()
    {
        const int segments = 512;
        var points = new Vector2[segments];
        float radius = Mathf.Max(0f, playAreaRadius);

        // Build a circle with texture coordinates measured in world units.
        for (int i = 0; i < segments; i++)
        {
            float angle = Mathf.Tau * i / segments;
            points[i] = new Vector2(
                Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        var ground = new Polygon2D
        {
            Name = "PlayAreaBackground",
            Polygon = points,
            UV = points,
            Texture = CreateGrassTexture(),
            TextureRepeat = CanvasItem.TextureRepeatEnum.Enabled,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            ZAsRelative = false,
            ZIndex = -4096
        };

        AddChild(ground);

        // Cover the screen behind the circular play area.
        var backdropLayer = new CanvasLayer
        {
            Name = "OutsideAreaBackground",
            Layer = -100
        };

        ground.AddChild(backdropLayer);

        var backdrop = new ColorRect
        {
            Name = "OutsideAreaColor",
            Color = _outsideAreaColor,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        backdropLayer.AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(
            Control.LayoutPreset.FullRect);
    }

    private ImageTexture CreateGrassTexture()
    {
        const int textureSize = 256;

        var image = Image.CreateEmpty(
            textureSize, textureSize, false, Image.Format.Rgba8);

        image.Fill(_playAreaColor);

        var random = new RandomNumberGenerator
        {
            Seed = unchecked((ulong)_grassSeed)
        };

        int pixelSize = Mathf.Clamp(_grassPixelSize, 1, 8);

        for (int i = 0; i < _grassCount; i++)
        {
            // Mix small dots with short horizontal grass marks.
            int width = pixelSize * random.RandiRange(1, 3);
            int height = pixelSize;

            // Align marks to a pixel grid for a consistent pixel-art look.
            int x = random.RandiRange(
                0, (textureSize - width) / pixelSize) * pixelSize;

            int y = random.RandiRange(
                0, (textureSize - height) / pixelSize) * pixelSize;

            Color color = random.Randf() < 0.65f
                ? _grassColor
                : _darkDotColor;

            image.FillRect(new Rect2I(x, y, width, height), color);
        }

        return ImageTexture.CreateFromImage(image);
    }
}