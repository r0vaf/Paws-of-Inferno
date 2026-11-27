using System.Collections.Generic;
using System.Linq;

namespace PawsofInferno.scripts;

using Godot;
using System;
public partial class PlayerCharacter
{

    public bool TryUpgradeWeapon(WeaponUsageInfo Weapon)
    {
        if (!Alive)
            return false;
        
        if (!Weapon.isAssigned || !Weapon.Instance.CanLevelUp || !Weapon.Instance.LevelUp())
            return false;

        UpgradeComplete();
        return true;
    }
    
    //Rolls enough random weapons to fill up empty slots
    public WeaponUsageInfo[] RollWeaponUnlocks()
    {
        int SlotsToGenerate = MyWeapons.Count(weapon => !IsInstanceValid(weapon));
        
        bool choosingStartingWeapon = WeaponCount() == 0;

        //Only have the option to present unequipped weapons
        var SelectionCandidates = WeaponUsageInfos
                .Select(info => info.Value)
                .Where(offer => !offer.isAssigned && (!choosingStartingWeapon || offer.CanBeStartingWeapon))
                .ToArray();
        
        Random.Shared.Shuffle(SelectionCandidates.AsSpan());
        
        return SelectionCandidates.Take(SlotsToGenerate).ToArray();
    }

    //Get all weapons who can level up
    public WeaponUsageInfo[] GetUpgradeableWeapons()
    {
        var SelectionCandidates = WeaponUsageInfos
            .Select(info => info.Value)
            .Where(offer => offer.isAssigned && offer.Instance.CanLevelUp)
            .ToArray();

        return SelectionCandidates;
    }
    
    public bool TryUnlockWeapon(WeaponUsageInfo Weapon)
    {
        if (!Alive || IsWeaponEquipped(Weapon))
            return false;

        int slot = Array.FindIndex(MyWeapons, weapon => !IsInstanceValid(weapon));
        if (slot < 0)
            return false;

        UnlockWeapon(Weapon);

        return true;
    }

    void UnlockWeapon(WeaponUsageInfo Weapon)
    {
        //Ensure Weapon is not already unlocked
        if (Weapon.isAssigned)
        {
            throw new Exception($"Tring to unlock weapon already assigned {Weapon}");
        }
        
        //Ensure We have space for the weapon
        int slot = Array.FindIndex(MyWeapons, weapon => !IsInstanceValid(weapon));
        
        if (slot < 0)
        {
            throw new Exception($"No available weapon slot trying to add {Weapon}");
        }
        
        var weapon = Weapon.WeaponPrefab.Instantiate<WeaponTemplate>();
        weapon.Wielder = this;

        MyWeapons[slot] = weapon;
        AddChild(weapon);

        //Reassign the update info struct
        Weapon.Instance = weapon;
        WeaponUsageInfos[Weapon.WeaponPrefab] = Weapon;
        
        UpgradeComplete();
    }

    void UpgradeComplete()
    {
        OnUpgradeComplete?.Invoke();
    }

    public Action OnUpgradeComplete;
    
    //Create Weapon Use Info for each weapon in the pool
    //Also make sure weapon pool contains only valid weapons
    private void InitializeWeaponPool()
    {
        foreach (PackedScene weaponPrefab in WeaponPool.Where(scene => IsInstanceValid(scene)).Distinct())
        {
            Node preview = weaponPrefab.Instantiate();
            if (preview is WeaponTemplate weapon)
                WeaponUsageInfos[weaponPrefab] = new WeaponUsageInfo
                {
                    WeaponPrefab = weaponPrefab,
                    DisplayName = weapon.WeaponName,
                    CanBeStartingWeapon = weapon.CanBeStartingWeapon
                };
            else
                GD.PushError($"Weapon pool scene {weaponPrefab.ResourcePath} must have a WeaponTemplate root.");
            preview.Free();
        }
    }

    public int WeaponCount()
    {
        int count = 0;
        foreach (var weapon in MyWeapons)
        {
            var isValid = IsInstanceValid(weapon);
            if (isValid) count++;
        }

        return count;
    }

    public bool CanUpgradeOrUnlock()
    {
        if (!Alive) return false; //If not alive, we can't level up
        if (MyWeapons.Any(weapon => !IsInstanceValid(weapon))) return true; //If Any empty slots, we can level up
        if (MyWeapons.Any(weapon => IsInstanceValid(weapon) && weapon.CanLevelUp)) return true; //If any weapon can level up, we can level up

        return false;

    }

    private Dictionary<PackedScene, WeaponUsageInfo> WeaponUsageInfos = new();
    //Keep Track of weapon pool contents and which weapons we have assigned
    public struct WeaponUsageInfo
    {
        public PackedScene WeaponPrefab;
        public bool isAssigned => IsInstanceValid(Instance);
        public string DisplayName;
        public WeaponTemplate Instance;
        public bool CanBeStartingWeapon;
    }
}