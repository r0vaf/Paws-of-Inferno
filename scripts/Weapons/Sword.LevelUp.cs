namespace PawsofInferno.scripts;

using Godot;

public partial class Sword
{
    public override bool LevelUp()
    {
        if (!CanLevelUp)
            return false;

        WeaponLevel++;
        Damage += DamageIncrease;

        switch (WeaponLevel)
        {
            case 2:
            case 4:
            case 6:
            case 8:
                AttackRegion.Scale *= SizeMultiplier;

                if (IsInstanceValid(_secondRegion))
                    _secondRegion.Scale = AttackRegion.Scale;

                _facingChanged = true;
                break;

            case 3:
            case 7:
            case 10:
                _swingSpeed *= SpeedMultiplier;
                break;

            case 5:
                // Duplicate the hitbox and animation without signal connections.
                NodePath spritePath = AttackRegion.GetPathTo(sprite);

                _secondRegion = (Area2D)AttackRegion.Duplicate(0);
                _secondRegion.Name = "SecondStrike";

                _secondSprite =
                    _secondRegion.GetNode<AnimatedSprite2D>(spritePath);
                _secondSprite.Autoplay = "";
                _secondSprite.Stop();
                _secondSprite.Hide();

                UpdateSecondRegion();
                AddChild(_secondRegion);
                _facingChanged = true;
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
                return "Strikes nearby enemies in the direction you face.";

            case 2:
            case 4:
            case 6:
            case 8:
                return $"{damageBonus}"
                    + $"\nStrike size increased by {(SizeMultiplier - 1f) * 100f:0.#}%.";

            case 3:
            case 7:
            case 10:
                return $"{damageBonus}"
                    + $"\nSwing speed increased by {(SpeedMultiplier - 1f) * 100f:0.#}%.";

            case 5:
                return $"{damageBonus}"
                    + "\nUnlocks a second strike behind you.";

            case 9:
                return damageBonus;

            default:
                return string.Empty;
        }
    }
}