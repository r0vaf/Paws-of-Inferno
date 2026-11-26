namespace PawsofInferno.scripts;

using Godot;

public abstract partial class RewardPuzzle : Area2D
{
    [Signal]
    public delegate void CompletedEventHandler(Vector2 worldPosition);

    public bool IsCompleted { get; private set; }

    protected void CompletePuzzle(bool removePuzzle = true)
    {
        // Each puzzle can award its reward only once.
        if (IsCompleted || IsQueuedForDeletion())
            return;

        IsCompleted = true;

        if (removePuzzle)
            QueueFree();

        EmitSignal(SignalName.Completed, GlobalPosition);
    }
}