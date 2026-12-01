namespace PawsofInferno.scripts;

using System;
using Godot;

public abstract partial class EnemyTemplate : CharacterTemplate {

    // ENEMY ATTRIBUTES
    [ExportGroup("Enemy Attributes")]
    [Export] public AttackType enemyType;
    [Export] public AttackType enemyDamage;
    [Export] public AttackType enemyWeakness;
    [Export] public AttackType enemyResistance;
    [Export] public float XPValue = 5.0f; // Default XP value for killing this enemy
    // ENEMY BEHAVIOR
    protected enum State {ROAMING, FOLLOWING, ATTACKING, FLEEING, HEALING}
    protected State _currentState;
    protected FacingDirection _currentFacingDirection;

    [Export] protected int reloadTime;
	[Export] protected double attackRange;
    protected bool _attacking;

    [ExportGroup("Drops")]
    [Export] public float dropChance = 0.05f;
    [Export] public PackedScene[] dropItems;

    [ExportGroup("Spawn Settings")]
    [Export] protected bool despawnOutOfRange = true;
    [Export] protected float despawnDistance = 1000f;

    public abstract Vector2 followTarget(double delta, Node2D target);
    public abstract void attack();
    public abstract void attackDone();
    public abstract void killEnemy(CharacterTemplate attacker = null);

    public void multiplyBaseHealth(float multiplier)
    {
        BaseHealth = (int) (BaseHealth * multiplier);
    }

    public void multiplyBaseDamage(float multiplier)
    {
        BaseStrength = (int) (BaseStrength * multiplier);
    }

    public void multiplyXPValue(float multiplier)
    {
        XPValue *= multiplier;
    }
    
    protected void rollForDrop()
    {
        if (dropItems == null || dropItems.Length == 0 ||
            GD.Randf() >= Mathf.Clamp(dropChance, 0f, 1f))
        {
            return;
        }

        var weights = new float[dropItems.Length];
        float totalWeight = 0f;

        // Temporarily instantiate each scene to read its saved weight.
        // These previews never enter the tree, so _Ready() won't run.
        for (int i = 0; i < dropItems.Length; i++)
        {
            if (dropItems[i] == null)
                continue;

            Node preview = dropItems[i].Instantiate();

            if (preview is ItemDropTemplate item)
            {
                weights[i] = Mathf.Max(0f, item.dropWeight);
                totalWeight += weights[i];
            }

            preview.Free();
        }

        if (totalWeight <= 0f)
            return;

        float roll = GD.Randf() * totalWeight;

        for (int i = 0; i < dropItems.Length; i++)
        {
            if (weights[i] <= 0f)
                continue;

            roll -= weights[i];

            if (roll > 0f)
                continue;

            var drop = dropItems[i].Instantiate<ItemDropTemplate>();
            drop.Position = Position;
            GetParent().AddChild(drop);
            return;
        }
    }

    protected void despawnIfOutOfRange()
    {
        if (!despawnOutOfRange)
            return;

        if (GetParent() == null)
            return;

        var player = GetParent().GetNodeOrNull<Node2D>("Player");
        if (player == null)
            return;

        if (Position.DistanceTo(player.Position) > despawnDistance)
            QueueFree();
    }

}