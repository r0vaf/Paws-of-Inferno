using System.Collections;
using System.Collections.Generic;
using Godot;

namespace PawsofInferno.scripts.UI;

public partial class LevelUpUnlocksScreen : CanvasLayer
{
    [Export]
    public Label ScreenHeader;

    [Export]
    public string FirstUnlcok;
    [Export]
    public string SubsequentUnlcok;
    

    [Export]
    public LevelUpUnlocksButton[] UpgradeButtons;

    public override void _Ready()
    {
        Hide();
        PlayerCharacter.Instance.LevelChanged += OnPlayerLeveledUp;
        PlayerCharacter.Instance.OnUpgradeComplete += UpgradeComplete;
    }

    public void OnPlayerLeveledUp(int playerLevel)
    {
        Show();
        GetTree().Paused = true;
        var NewUnlocks = new Stack<PlayerCharacter.WeaponUsageInfo>(PlayerCharacter.Instance.RollWeaponUnlocks());
        var AllowedUpgrades = new Stack<PlayerCharacter.WeaponUsageInfo>( PlayerCharacter.Instance.GetUpgradeableWeapons());

        //Do We already have a weapon?
        ScreenHeader.Text = (PlayerCharacter.Instance.WeaponCount() == 0) ?  FirstUnlcok : SubsequentUnlcok;
        
        foreach (LevelUpUnlocksButton upgradeButton in UpgradeButtons)
        {
            upgradeButton.Show();
            if (NewUnlocks.Count > 0)
            {
                upgradeButton.ApplyInfo(NewUnlocks.Pop());
                continue;
            }

            if (AllowedUpgrades.Count > 0)
            {
                upgradeButton.ApplyInfo(AllowedUpgrades.Pop());
                continue;
            }
            upgradeButton.Hide();
        }
        
        UpgradeButtons[0].GrabFocus();
    }

    public void UpgradeComplete()
    {
        GetTree().Paused = false;
        Hide();
    }
}