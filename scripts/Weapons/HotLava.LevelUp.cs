namespace PawsofInferno.scripts;

using Godot;

public partial class HotLava
{
    public override bool LevelUp()
    {
        if (!CanLevelUp)
            return false;

        WeaponLevel++;
        Damage += DamageIncrease;
        // Starting Strength multiplier is 0.2
        StrengthMultiplier += 0.1f;

        switch (WeaponLevel)
        {
            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                Range *= SizeMultiplier;
                UpdateRadius();
                break;

            case 5:
                AttackDuration /= 1.5f;
                _secondsUntilTick /= 1.5;
                break;
        }

        if (DEBUG)
            GD.Print($"{WeaponName} level {Level}: {LevelUpPrint()}");

        return true;
    }

    // Describes the upgrade received at the current weapon level.
    public string LevelUpPrint()
    {
        string damageBonus = $"+{DamageIncrease} damage";
        string strengthBonus = "+0.1 Strength multiplier.";

        switch (WeaponLevel)
        {
            case 1:
                return "Creates a lava zone that repeatedly damages nearby enemies.";

            case 2:
            case 4:
            case 6:
            case 8:
                return $"{damageBonus}\n{strengthBonus}"
                    + $"\nRange increased by {(SizeMultiplier - 1f) * 100f:0.#}%.";

            case 3:
            case 7:
            case 9:
            case 10:
                return $"{damageBonus}\n{strengthBonus}";

            case 5:
                return $"{damageBonus}\n{strengthBonus}"
                    + "\nLava deals damage 1.5× as often.";

            default:
                return string.Empty;
        }
    }
}