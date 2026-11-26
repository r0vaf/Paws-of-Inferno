namespace PawsofInferno.scripts;

public partial class Compass
{
    public override bool LevelUp()
    {
        if (!CanLevelUp || !IsInstanceValid(_player) ||
            !_player.IsNodeReady() || !_player.Alive)
            return false;

        WeaponLevel++;

        switch (WeaponLevel)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 9:
                _player.IncreaseMaxHealth(_maxHealthIncrease);
                break;

            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                _player.IncreaseStrength(_strengthIncrease);
                break;
        }

        if (DEBUG)
            Godot.GD.Print($"{WeaponName}: Level {Level}. {LevelUpPrint()}");

        return true;
    }

    public string LevelUpPrint()
    {
        switch (Level)
        {
            case 1:
                return
                    $"Point toward the nearest unfinished puzzle.\n" +
                    $"+{_maxHealthIncrease} max HP and current HP.";

            case 3:
            case 7:
            case 9:
                return $"+{_maxHealthIncrease} max HP and current HP.";

            case 5:
                return
                    $"+{_maxHealthIncrease} max HP and current HP.\n" +
                    "Unlock a second pointer that always points toward the door.";

            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                return $"+{_strengthIncrease} player Strength.";

            default:
                return "";
        }
    }
}