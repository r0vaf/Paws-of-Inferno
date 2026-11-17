namespace PawsofInferno.scripts;

using Godot;

public abstract partial class RewardPuzzle : Area2D
{
    [Signal] public delegate void CompletedEventHandler(Vector2 worldPosition);

    protected void CompletePuzzle()
    {
        if (IsQueuedForDeletion())
            return;

        QueueFree();
        EmitSignal(SignalName.Completed, GlobalPosition);
    }
}