using System;
using Godot;

namespace PawsofInferno.scripts.UI;

public partial class LevelUpUnlocksButton : Button
{
    public PlayerCharacter.WeaponUsageInfo UnlockOffer;

    public override void _Ready()
    {
        Pressed += OnPressed;
    }

    public void ApplyInfo(PlayerCharacter.WeaponUsageInfo WeaponUsageInfo)
    {
        UnlockOffer = WeaponUsageInfo;

        if (UnlockOffer.isAssigned)
        {
            Text = $"{UnlockOffer.Instance.WeaponName}  Lv. {UnlockOffer.Instance.Level} → {UnlockOffer.Instance.Level + 1}";
        }
        else
        {
            Text = $"Unlock {UnlockOffer.DisplayName}";
        }
        
    }

    void OnPressed()
    {
        if (UnlockOffer.isAssigned)
        {
            if (!PlayerCharacter.Instance.TryUpgradeWeapon(UnlockOffer)) throw new Exception($"Failed to upgrade weapon {UnlockOffer.Instance}");

        }
        else
        {
            if (!PlayerCharacter.Instance.TryUnlockWeapon(UnlockOffer)) throw new Exception($"Failed to unlock weapon {UnlockOffer.Instance}");
        }
    }
}