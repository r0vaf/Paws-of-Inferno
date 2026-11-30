namespace PawsofInferno.scripts;

public partial class BioenergySiphon
{
    public override bool LevelUp()
    {
        if (!CanLevelUp)
            return false;

        WeaponLevel++;

        // Every upgrade increases Strength scaling.
        // Starting Strength multiplier is 1.0
        StrengthMultiplier += 0.1f;

        switch (WeaponLevel)
        {
            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                MaxTargets++;
                DamageMultiplier += AdditionalDamageMultiplier;
                break;

            case 3:
            case 7:
                Range *= RangeMultiplier;

                if (_targetCircle != null)
                    UpdateRadius();

                break;

            case 5:
                StrengthMultiplier += 0.1f;
                HealingPerTarget++;
                break;
        }

        return true;
    }

    public string LevelUpPrint()
    {
        switch (Level)
        {
            case 1:
                return "Drain nearby enemies to deal damage and restore health.";

            case 2:
            case 4:
            case 6:
            case 8:
            case 10:
                return
                    "+0.1 Strength multiplier.\n" +
                    $"+{AdditionalDamageMultiplier:0.##} Damage multiplier.\n" +
                    "+1 target.";

            case 3:
            case 7:
                return
                    "+0.1 Strength multiplier.\n" +
                    $"Range ×{RangeMultiplier:0.##}.";

            case 5:
                return
                    "+0.2 Strength multiplier.\n" +
                    "+1 healing per target.";

            case 9:
                return "+0.1 Strength multiplier.";

            default:
                return "";
        }
    }
}