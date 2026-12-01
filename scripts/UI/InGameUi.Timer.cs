using Godot;

public partial class InGameUi
{
    [Export] private Label _runTimerLabel = null!;

    private double _elapsedSeconds;

    public override void _Process(double delta)
    {
        _elapsedSeconds += delta;
            
        int minutes = (int)(_elapsedSeconds / 60);
        int seconds = (int)(_elapsedSeconds % 60);

        _runTimerLabel.Text = $"{minutes:D2} : {seconds:D2}";
    } 
}
