namespace PawsofInferno.scripts;

using Godot;

public partial class Gun
{
    public override bool LevelUp()
    {
        if (!CanLevelUp)
            return false;

        WeaponLevel++;
        Damage += DamageIncrease;
        // Starting Strength multiplier is 1.0
        StrengthMultiplier += 0.2f;

        switch (WeaponLevel)
        {
            case 3:
            case 7:
                AttackDuration = Mathf.Max(
                    0.1f, AttackDuration - DecreaseAttackDuration);
                break;

            case 5:
                SecondaryIcon.Show();
                break;

            case 10:
                StrengthMultiplier += 1.2f;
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

        switch (WeaponLevel)
        {
            case 1:
                return "One gun fires at nearby enemies.";

            case 2:
            case 4:
            case 6:
            case 8:
            case 9:
                return $"{damageBonus}\n+0.2 Strength multiplier.";

            case 3:
            case 7:
                return $"{damageBonus}\n+0.2 Strength multiplier."
                    + $"\nCooldown reduced by {DecreaseAttackDuration:0.##} seconds.";

            case 5:
                return $"{damageBonus}\n+0.2 Strength multiplier."
                    + "\nUnlocks a second gun.";

            case 10:
                return $"{damageBonus}\n+1.4 Strength multiplier.";

            default:
                return string.Empty;
        }
    }
}