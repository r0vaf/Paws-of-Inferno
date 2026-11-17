namespace PawsofInferno.scripts;

using Godot;

public partial class Door : Area2D
{
    [Export] private int _requiredKeys = 1;
    [Export] private KeyPickup[] _keys = System.Array.Empty<KeyPickup>();

    private AnimatedSprite2D _sprite;
    private Label _keysLabel;
    private int _keysRemaining;
    private bool _opened;

    [Signal] public delegate void PlayerExitedEventHandler();

    private Area2D _exitArea;
    private bool _fullyOpen;
    private bool _playerExited;

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _keysLabel = GetNodeOrNull<Label>("KeysRemaining");

        _keysRemaining = Mathf.Max(0, _requiredKeys);
        UpdateKeyLabel();
        _sprite.Play("closed");

        foreach (KeyPickup key in _keys)
        {
            if (IsInstanceValid(key))
                key.Collected += OnKeyCollected;
        }

        BodyEntered += OnBodyEntered;

        _exitArea = GetNode<Area2D>("ExitArea");
        _exitArea.BodyEntered += TryPlayerExit;
        _sprite.AnimationFinished += OnDoorAnimationFinished;
    }

    public void OnKeyCollected()
    {
        // Update the count now. The player still has to return to the door.
        _keysRemaining = Mathf.Max(0, _keysRemaining - 1);
        UpdateKeyLabel();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (_opened || _keysRemaining > 0 ||
            body is not PlayerCharacter player || !player.Alive)
        {
            return;
        }

        _opened = true;
        _sprite.Play("open");
    }

    private void UpdateKeyLabel()
    {
        if (_keysLabel != null)
            _keysLabel.Text = $"Keys remaining: {_keysRemaining}";
    }

    private void OnDoorAnimationFinished()
    {
        if (!_opened || _sprite.Animation != "open")
            return;

        _fullyOpen = true;

        // The player may already be standing in the doorway as it opens.
        foreach (Node2D body in _exitArea.GetOverlappingBodies())
            TryPlayerExit(body);
    }

    private void TryPlayerExit(Node2D body)
    {
        if (!_fullyOpen || _playerExited ||
            body is not PlayerCharacter player || !player.Alive)
        {
            return;
        }

        _playerExited = true;
        EmitSignal(SignalName.PlayerExited);
    }
}