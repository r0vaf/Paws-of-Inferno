namespace PawsofInferno.scripts;

public partial class PlayerCharacter
{
    public void IncreaseStrength(int amount)
    {
        if (Alive && amount > 0)
            _currentStrength += amount;
    }

    public void IncreaseMaxHealth(int amount)
    {
        if (!Alive || amount <= 0)
            return;

        // Increase current HP too, preserving the amount of missing health.
        _currentMaxHealth += amount;
        heal(amount);
    }
}