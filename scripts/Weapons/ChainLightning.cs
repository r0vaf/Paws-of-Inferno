namespace PawsofInferno.scripts;

using System.Collections.Generic;
using Godot;

public partial class ChainLightning : WeaponTemplate
{
    [ExportGroup("Chain Lightning Settings")]
    [Export] private float JumpRange = 100f;
    [Export] private int JumpsPerChain = 1;

    [ExportGroup("Stat Increases")]
    [Export] private int DamageIncrease = 1;
    [Export] private float CastRangeMultiplier = 1.15f;

    [ExportGroup("Imports")]
    [Export] private AudioStreamPlayer AttackSFX;

    private Area2D _castArea;
    private CircleShape2D _castCircle;
    private Line2D _bolt;
    private Line2D _secondBolt;
    private Timer _cooldown;
    private Timer _boltTimer;

    public override bool CanLevelUp => Level < MaxWeaponLevel;

    public override void _Ready()
    {
        _castArea = GetNode<Area2D>("CastArea");
        _bolt = GetNode<Line2D>("Bolt");
        _cooldown = GetNode<Timer>("Cooldown");

        // Use the weapon's Range for this instance's cast radius.
        var castShape = _castArea.GetNode<CollisionShape2D>("CollisionShape2D");
        _castCircle = (CircleShape2D)castShape.Shape.Duplicate();
        _castCircle.Radius = Range;
        castShape.Shape = _castCircle;

        // Keep the bolts at their strike positions as the player moves.
        _bolt.TopLevel = true;
        _bolt.ClearPoints();

        _secondBolt = (Line2D)_bolt.Duplicate(0);
        _secondBolt.Name = "SecondBolt";
        AddChild(_secondBolt);
        _secondBolt.TopLevel = true;

        _cooldown.OneShot = true;
        _cooldown.Timeout += attackFinished;

        _boltTimer = new Timer { OneShot = true, WaitTime = 0.15 };
        AddChild(_boltTimer);
        _boltTimer.Timeout += ClearBolts;
    }

    public override void _PhysicsProcess(double delta)
    {
        CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;

        if (IsInstanceValid(wielder) && wielder.Alive)
            attack(wielder._currentStrength, wielder);
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (IsAttacking || !IsInstanceValid(wielder) || !wielder.Alive)
            return;

        var usedTargets = new HashSet<EnemyTemplate>();
        Vector2 origin = _castArea.GlobalPosition;
        var candidates = _castArea.GetOverlappingBodies();

        EnemyTemplate first = FindNearest(
            candidates, origin, float.PositiveInfinity, usedTargets);

        if (first == null)
            return;

        usedTargets.Add(first);

        // Reserve both initial targets before either chain starts jumping.
        EnemyTemplate second = null;
        if (Level >= 5)
        {
            second = FindNearest(
                candidates, origin, float.PositiveInfinity, usedTargets);

            if (second != null)
                usedTargets.Add(second);
        }

        IsAttacking = true;
        _cooldown.Start(AttackDuration);

        AttackSFX?.Play();

        var hostiles = GetTree().GetNodesInGroup("Hostiles");
        int damage = Damage + damageBonus / 10;

        ClearBolts();
        CastChain(_bolt, origin, first, hostiles, usedTargets, damage, wielder);

        if (second != null)
            CastChain(_secondBolt, origin, second, hostiles, usedTargets, damage, wielder);

        _boltTimer.Start();
    }

    private void CastChain(
        Line2D bolt, Vector2 origin, EnemyTemplate target, IEnumerable<Node> hostiles,
        HashSet<EnemyTemplate> usedTargets, int damage, CharacterTemplate wielder)
    {
        bolt.AddPoint(bolt.ToLocal(origin));

        // Jump 0 is the initial strike.
        for (int jump = 0; jump <= JumpsPerChain; jump++)
        {
            if (!IsInstanceValid(target) || !target.Alive)
                break;

            Vector2 impact = target.GlobalPosition;
            AddBoltSegment(bolt, origin, impact);
            target.TakeDamage(damage, AttackType.MAGIC, wielder);

            if (jump == JumpsPerChain)
                break;

            target = FindNearest(hostiles, impact, JumpRange, usedTargets);
            if (target == null)
                break;

            usedTargets.Add(target);
            origin = impact;
        }
    }

    private static EnemyTemplate FindNearest(
        IEnumerable<Node> candidates, Vector2 origin, float radius,
        HashSet<EnemyTemplate> usedTargets)
    {
        EnemyTemplate nearest = null;
        float bestDistanceSquared = radius * radius;

        foreach (Node node in candidates)
        {
            if (!IsInstanceValid(node) || node is not EnemyTemplate enemy ||
                !enemy.Alive || usedTargets.Contains(enemy))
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

        bolt.AddPoint(bolt.ToLocal(start.Lerp(end, 0.33f) + sideways * jaggedness));
        bolt.AddPoint(bolt.ToLocal(start.Lerp(end, 0.66f) - sideways * jaggedness));
        bolt.AddPoint(bolt.ToLocal(end));
    }

    private void ClearBolts()
    {
        _bolt.ClearPoints();
        _secondBolt.ClearPoints();
    }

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
                JumpsPerChain += 2;
                break;

            case 3:
            case 7:
                Range *= CastRangeMultiplier;
                _castCircle.Radius = Range;
                break;
        }

        return true;
    }

    public override void attackFinished() => IsAttacking = false;

    public override void updateFaceDirection(FacingDirection facingDirection) { }
}