using Godot;

public partial class LavaFill : Node2D
{
    public override void _Draw()
    {
        if (GetParent<CollisionShape2D>().Shape is CircleShape2D circle)
        {
            DrawCircle(Vector2.Zero, circle.Radius, new Color(0.85f, 0.06f, 0.02f, 0.30f));
            GD.Print($"LAVA DRAW | Radius {circle.Radius}");
        }
    }
}