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
}