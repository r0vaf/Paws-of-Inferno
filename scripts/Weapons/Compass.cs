namespace PawsofInferno.scripts;

using Godot;

public partial class Compass : WeaponTemplate
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("CompassSettings")]
    [Export] private string _puzzleGroup = "Puzzle";
    [Export] private string _doorGroup = "Door";
    [Export] private float _iconAngleOffset = 0f;

    [ExportSubgroup("StatIncreases")]
    [Export] private int _strengthIncrease = 5;
    [Export] private int _maxHealthIncrease = 20;

    private PlayerCharacter _player;
    private int _lastAppliedLevel;

    public override bool CanLevelUp => Level < MaxWeaponLevel;

    public override void _Ready()
    {
        Wielder ??= GetParent() as PlayerCharacter;
        _player = Wielder as PlayerCharacter;

        if (!IsInstanceValid(_player) ||
            !IsInstanceValid(PrimaryIcon) ||
            !IsInstanceValid(SecondaryIcon))
        {
            GD.PushError($"{Name}: assign a player Wielder and both icons.");
            SetProcess(false);
            return;
        }

        // Aim after WeaponOrbit positions the icons.
        ProcessPriority = 1;
        SecondaryIcon.Hide();

        WeaponLevel = 0;
        // Wait until the player's initial stats are ready.
        Callable.From(() => LevelUp()).CallDeferred();
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(_player) || !_player.Alive)
        {
            PrimaryIcon.Hide();
            SecondaryIcon.Hide();
            return;
        }

        Node2D objective = FindNearestObjective();
        Door door = FindDoor();

        if (Level >= 5)
        {
            AimIcon(PrimaryIcon, objective);
            AimIcon(SecondaryIcon, door);
        }
        else
        {
            AimIcon(PrimaryIcon, objective ?? (door?.HasAllKeys == true ? door : null));
            SecondaryIcon.Hide();
        }
    }

    private Node2D FindNearestObjective()
    {
        Node2D nearest = null;
        float bestDistance = float.PositiveInfinity;

        foreach (Node node in GetTree().GetNodesInGroup(_puzzleGroup))
        {
            if (node is not Node2D target || target.IsQueuedForDeletion())
                continue;

            bool isObjective = target switch
            {
                RewardPuzzle puzzle => !puzzle.IsCompleted,
                KeyPickup key => !key.IsCollected,
                _ => false
            };

            if (!isObjective)
                continue;

            float distance = _player.GlobalPosition.DistanceSquaredTo(target.GlobalPosition);
            if (distance < bestDistance)
            {
                nearest = target;
                bestDistance = distance;
            }
        }

        return nearest;
    }

    private Door FindDoor()
    {
        foreach (Node node in GetTree().GetNodesInGroup(_doorGroup))
        {
            if (node is Door door &&
                IsInstanceValid(door) && !door.IsQueuedForDeletion())
            {
                return door;
            }
        }

        return null;
    }

    private void AimIcon(Sprite2D icon, Node2D target)
    {
        icon.Visible = IsInstanceValid(target);

        if (!icon.Visible)
            return;

        Vector2 direction = target.GlobalPosition - icon.GlobalPosition;
        if (!direction.IsZeroApprox())
            icon.GlobalRotation = direction.Angle() + Mathf.DegToRad(_iconAngleOffset);
    }

    public override void attack(int damageBonus, CharacterTemplate wielder) { }
    public override void attackFinished() { }
    public override void updateFaceDirection(FacingDirection facingDirection) { }
}