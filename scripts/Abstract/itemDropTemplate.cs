namespace PawsofInferno.scripts;

using Godot;

public abstract partial class ItemDropTemplate : Area2D
{
    [Signal] public delegate void CollectedEventHandler();

    [ExportGroup("Imports")]
    [Export] protected AudioStreamPlayer CollectSFX;
    [Export] protected AnimatedSprite2D Sprite;

    protected bool _collected;

    protected abstract void OnBodyEntered(Node2D body);

    protected void OnAnimationFinished()
	{
		// Leave the key visible until the pickup animation finishes.
		if (_collected && Sprite.Animation == "collected")
			QueueFree();
	}
}