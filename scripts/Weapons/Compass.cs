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

        AimIcon(PrimaryIcon, FindNearestPuzzle());

        if (Level >= 5)
            AimIcon(SecondaryIcon, FindDoor());
        else
            SecondaryIcon.Hide();
    }

    private RewardPuzzle FindNearestPuzzle()
    {
        RewardPuzzle nearest = null;
        float bestDistance = float.PositiveInfinity;

        foreach (Node node in GetTree().GetNodesInGroup(_puzzleGroup))
        {
            if (node is not RewardPuzzle puzzle ||
                !IsInstanceValid(puzzle) ||
                puzzle.IsCompleted || puzzle.IsQueuedForDeletion())
                continue;

            // Select the nearest unfinished puzzle relative to the player.
            float distance = _player.GlobalPosition.DistanceSquaredTo(
                puzzle.GlobalPosition);

            if (distance < bestDistance)
            {
                nearest = puzzle;
                bestDistance = distance;
            }
        }

        return nearest;
    }

    private Node2D FindDoor()
    {
        foreach (Node node in GetTree().GetNodesInGroup(_doorGroup))
        {
            if (node is Node2D door &&
                IsInstanceValid(door) && !door.IsQueuedForDeletion())
                return door;
        }

        return null;
    }

    private void AimIcon(Sprite2D icon, Node2D target)
    {
        // Hide the pointer when no matching destination remains.
        icon.Visible = IsInstanceValid(target);

        if (!icon.Visible)
            return;

        Vector2 direction = target.GlobalPosition - icon.GlobalPosition;

        if (!direction.IsZeroApprox())
        {
            icon.GlobalRotation =
                direction.Angle() + Mathf.DegToRad(_iconAngleOffset);
        }
    }

    // Compass provides navigation and stat bonuses rather than attacks.
    public override void attack(int damageBonus, CharacterTemplate wielder) { }
    public override void attackFinished() { }
    public override void updateFaceDirection(FacingDirection facingDirection) { }
}