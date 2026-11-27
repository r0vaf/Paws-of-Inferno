using System.Linq;

namespace PawsofInferno.scripts;

public partial class PlayerCharacter
{
    // Player Leveling Attributes
    public int _currentLevel { get; private set; } = 0; // Current level of the player
    public int  MaxLevel { get; private set; } = 1000; //
    public float _currentXP { get; private set; } = 0f; // Current XP the player has
    public float _currentMaxXP { get; private set; } = 100f; // Default XP needed for leveling up

    public float XPMULTIPLIER { get; private set; } = 1.5f; // Multiplier for XP needed for next level
    
    
    public void GainXP(float amount)
    {
        _currentXP += amount;
        EmitSignal(SignalName.XPChanged, _currentXP);
    }
    
    //Done every frame to allow user to get their unlock before processing a new one
    //Game is paused while user gets unlocks
    //While game is paused this method is not called from process
    void CheckForLevelUps()
    {
        if (_currentLevel < MaxLevel && _currentXP >= _currentMaxXP && CanUpgradeOrUnlock())
        {
            _currentLevel++;
            _currentXP -= _currentMaxXP; //Subtract a whole levels worth of XP (don't set to zero so extra xp contributes to the next level)
            _currentMaxXP *= XPMULTIPLIER;
            
            EmitSignal(SignalName.LevelChanged, _currentLevel);
            EmitSignal(SignalName.XPChanged, _currentXP); //also trigger xp slider update

            // Player Stats increase on level up
            _currentStrength += 2;
        }
    }
}