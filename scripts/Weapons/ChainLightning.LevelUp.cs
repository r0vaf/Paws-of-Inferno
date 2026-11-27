namespace PawsofInferno.scripts;

public partial class ChainLightning
{
    public override bool LevelUp()
    {
        if (!CanLevelUp)
            return false;

        WeaponLevel++;
        Damage += DamageIncrease;
        // Starting Strength multiplier is 0.5
        StrengthMultiplier += 0.2f;

        switch (WeaponLevel)
        {
            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                JumpsPerChain++;
                break;

            case 3:
            case 7:
                Range *= CastRangeMultiplier;

                if (_castCircle != null)
                    _castCircle.Radius = Range;

                break;

            // The attack code enables the second strike at level 5.
        }

        return true;
    }

    public string LevelUpPrint()
    {
        string damageUpgrade =
            $"+{DamageIncrease} damage.\n+0.2 Strength multiplier.";

        switch (Level)
        {
            case 1:
                return "Strike an enemy, then jump to one additional enemy.";

            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                return $"{damageUpgrade}\n+1 jump per chain.";

            case 3:
            case 7:
                return $"{damageUpgrade}\nRange ×{CastRangeMultiplier:0.##}.";

            case 5:
                return $"{damageUpgrade}\nFire a second chain at another enemy.";

            case 9:
                return damageUpgrade;

            default:
                return "";
        }
    }
}