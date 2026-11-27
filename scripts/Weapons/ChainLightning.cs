namespace PawsofInferno.scripts;

using System.Collections.Generic;
using Godot;

public partial class ChainLightning : WeaponTemplate
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("ChainLightningSettings")]
    [Export] private float JumpRange = 100f;
    [Export] private int JumpsPerChain = 1;

    [ExportSubgroup("StatIncreases")]
    [Export] private int DamageIncrease = 1;
    [Export] private int JumpsPerChainIncrease = 2;
    [Export] private float CastRangeMultiplier = 1.15f;

    [ExportGroup("Imports")]
    [Export] private Area2D _castArea;
    [Export] private CollisionShape2D _collisionShape;
    [Export] private Line2D _bolt;
    [Export] private Timer _cooldown;
    [Export] private AudioStreamPlayer AttackSFX;

    private CircleShape2D _castCircle;
    private Line2D _secondBolt;
    private Timer _boltTimer;

    public override bool CanLevelUp => Level < MaxWeaponLevel;

    public override void _Ready()
    {
        Wielder ??= GetParent() as CharacterTemplate;

        if (!IsInstanceValid(Wielder) ||
            !IsInstanceValid(_castArea) ||
            !IsInstanceValid(_collisionShape) ||
            !IsInstanceValid(_bolt) ||
            !IsInstanceValid(_cooldown))
        {
            GD.PushError(
                $"{Name}: assign Wielder, Cast Area, Collision Shape, " +
                "Bolt, and Cooldown.");

            SetPhysicsProcess(false);
            return;
        }

        if (Range <= 0f || AttackDuration <= 0f)
        {
            GD.PushError($"{Name}: Range and Attack Duration must be positive.");
            SetPhysicsProcess(false);
            return;
        }

        // Each weapon gets its own shape, using the inherited Range.
        _castCircle = new CircleShape2D { Radius = Range };
        _collisionShape.Shape = _castCircle;

        // Bolts stay at their strike positions while the player moves.
        _bolt.TopLevel = true;
        _bolt.ClearPoints();

        _secondBolt = (Line2D)_bolt.Duplicate(0);
        _secondBolt.Name = "SecondBolt";
        AddChild(_secondBolt);
        _secondBolt.TopLevel = true;

        _cooldown.Stop();
        _cooldown.OneShot = true;
        _cooldown.Timeout += attackFinished;

        // This internal timer controls the flash, not the attack cooldown.
        _boltTimer = new Timer { OneShot = true, WaitTime = 0.15 };
        AddChild(_boltTimer);
        _boltTimer.Timeout += ClearBolts;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsInstanceValid(Wielder) || !Wielder.Alive)
        {
            _cooldown.Stop();
            _boltTimer.Stop();
            attackFinished();
            ClearBolts();
            return;
        }

        attack(Wielder._currentStrength, Wielder);
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (_castCircle == null || IsAttacking ||
            !IsInstanceValid(wielder) || !wielder.Alive)
            return;

        var usedTargets = new HashSet<EnemyTemplate>();
        var candidates = _castArea.GetOverlappingBodies();
        Vector2 origin = _castArea.GlobalPosition;

        EnemyTemplate first = FindNearest(
            candidates, origin, Range, usedTargets, wielder);

        if (first == null)
            return;

        usedTargets.Add(first);

        // Reserve both starting targets before either chain begins jumping.
        EnemyTemplate second = null;

        if (Level >= 5)
        {
            second = FindNearest(
                candidates, origin, Range, usedTargets, wielder);

            if (second != null)
                usedTargets.Add(second);
        }

        IsAttacking = true;
        _cooldown.Start(AttackDuration);
        AttackSFX?.Play();

        int damage = Mathf.Max(0, Mathf.RoundToInt(
            Damage + damageBonus * StrengthMultiplier));

        var hostiles = GetTree().GetNodesInGroup("Hostiles");

        ClearBolts();
        CastChain(_bolt, origin, first, hostiles, usedTargets, damage, wielder);

        if (second != null)
        {
            CastChain(
                _secondBolt, origin, second,
                hostiles, usedTargets, damage, wielder);
        }

        _boltTimer.Start();

        if (DEBUG)
            GD.Print($"{Name}: Cast lightning. Damage per target: {damage}");
    }

    private void CastChain(
        Line2D bolt,
        Vector2 origin,
        EnemyTemplate target,
        IEnumerable<Node> hostiles,
        HashSet<EnemyTemplate> usedTargets,
        int damage,
        CharacterTemplate wielder)
    {
        bolt.AddPoint(bolt.ToLocal(origin));

        // Jump 0 hits the starting target; later jumps hit additional enemies.
        for (int jump = 0; jump <= JumpsPerChain; jump++)
        {
            if (!IsInstanceValid(target) ||
                target.IsQueuedForDeletion() || !target.Alive)
                break;

            Vector2 impact = target.GlobalPosition;
            AddBoltSegment(bolt, origin, impact);
            target.TakeDamage(damage, MyAttackType, wielder);

            if (jump == JumpsPerChain)
                break;

            target = FindNearest(
                hostiles, impact, JumpRange, usedTargets, wielder);

            if (target == null)
                break;

            // Both chains share this set so an enemy is hit only once per cast.
            usedTargets.Add(target);
            origin = impact;
        }
    }

    private static EnemyTemplate FindNearest(
        IEnumerable<Node> candidates,
        Vector2 origin,
        float radius,
        HashSet<EnemyTemplate> usedTargets,
        CharacterTemplate wielder)
    {
        EnemyTemplate nearest = null;
        float bestDistanceSquared = radius * radius;

        foreach (Node node in candidates)
        {
            if (node is not EnemyTemplate enemy ||
                !IsInstanceValid(enemy) || enemy.IsQueuedForDeletion() ||
                !enemy.Alive || enemy.MyTeam == wielder.MyTeam ||
                usedTargets.Contains(enemy))
                continue;

            float distanceSquared = origin.DistanceSquaredTo(enemy.GlobalPosition);

            if (distanceSquared <= bestDistanceSquared)
            {
                nearest = enemy;
                bestDistanceSquared = distanceSquared;
            }
        }

        return nearest;
    }

    private static void AddBoltSegment(Line2D bolt, Vector2 start, Vector2 end)
    {
        Vector2 direction = end - start;
        Vector2 sideways = new Vector2(-direction.Y, direction.X).Normalized();
        float jaggedness = Mathf.Min(14f, direction.Length() * 0.2f);

        // Offset intermediate points to give each segment a lightning shape.
        bolt.AddPoint(bolt.ToLocal(
            start.Lerp(end, 0.33f) + sideways * jaggedness));

        bolt.AddPoint(bolt.ToLocal(
            start.Lerp(end, 0.66f) - sideways * jaggedness));

        bolt.AddPoint(bolt.ToLocal(end));
    }

    private void ClearBolts()
    {
        _bolt.ClearPoints();
        _secondBolt.ClearPoints();
    }

    public override void attackFinished()
    {
        IsAttacking = false;
    }

    // Lightning targets enemies independently of the player's facing.
    public override void updateFaceDirection(FacingDirection facingDirection) { }
}