namespace PawsofInferno.scripts;

using Godot;

public partial class EnvironmentGeneration
{
    [ExportGroup("Puzzle Arrow Settings")]
    [Export] private PackedScene _puzzleArrowScene;
    [Export(PropertyHint.Range, "0,4096,1,or_greater")]
    private float _puzzleArrowDistance = 200f;

    private void GeneratePuzzleArrow(Vector2 puzzlePosition)
    {
        if (_puzzleArrowScene == null || puzzlePosition == Vector2.Zero)
            return;

        Vector2 direction = puzzlePosition.Normalized();
        var arrow = _puzzleArrowScene.Instantiate<Node2D>();
        arrow.Position = direction * _puzzleArrowDistance;
        arrow.Rotation = direction.Angle() + Mathf.Pi / 2f;
        AddChild(arrow);
    }
}
