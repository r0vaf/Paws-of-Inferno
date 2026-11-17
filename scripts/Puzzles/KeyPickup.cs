namespace PawsofInferno.scripts;

using Godot;

public partial class KeyPickup : Area2D
{
    [Signal] public delegate void CollectedEventHandler();

    private AnimatedSprite2D _sprite;
    private bool _collected;

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _sprite.AnimationFinished += OnAnimationFinished;
        BodyEntered += OnBodyEntered;
        _sprite.Play("idle");
    }

    private void OnBodyEntered(Node2D body)
    {
        // Only a living player can collect the key, and it can only happen once.
        if (_collected || body is not PlayerCharacter player || !player.Alive)
            return;

        _collected = true;
        _sprite.Play("collected");
        EmitSignal(SignalName.Collected);
    }

    private void OnAnimationFinished()
    {
        // Leave the key visible until the pickup animation finishes.
        if (_collected && _sprite.Animation == "collected")
            QueueFree();
    }
}