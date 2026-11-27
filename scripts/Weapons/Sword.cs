namespace PawsofInferno.scripts;

using System.Collections.Generic;
using Godot;

public partial class Sword : WeaponTemplate
{
    [ExportGroup("Settings")]
    [Export] private bool DEBUG = false;

    [ExportSubgroup("StatIncreases")]
    [Export] private float SizeMultiplier = 1.15f;
    [Export] private float SpeedMultiplier = 1.2f;
    [Export] private int DamageIncrease = 5;

    [ExportGroup("Imports")]
    [Export] private AudioStreamPlayer AttackSFX;
    [Export] private Area2D AttackRegion;
    [Export] private AnimatedSprite2D sprite;
    [Export] private Timer _cooldown;

    private readonly HashSet<EnemyTemplate> _targets = new();

    private Area2D _secondRegion;
    private AnimatedSprite2D _secondSprite;
    private Vector2 _rightOffset;
    private float _rightRotation;
    private float _facingAngle;
    private float _swingSpeed = 1f;
    private bool _facingChanged;

    public override bool CanLevelUp => Level < MaxWeaponLevel;

    public override void _Ready()
    {
        Wielder ??= GetParent() as CharacterTemplate;

        if (AttackRegion == null || sprite == null ||
            _cooldown == null || sprite.SpriteFrames == null ||
            !sprite.SpriteFrames.HasAnimation("attack"))
        {
            GD.PushError($"{Name}: assign AttackRegion, Cooldown and a sprite with an attack animation.");
            SetPhysicsProcess(false);
            return;
        }

        // Store the starting transform for rotating the attack area.
        _rightOffset = AttackRegion.Position;
        _rightRotation = AttackRegion.Rotation;

        sprite.Autoplay = "";
        sprite.Stop();
        sprite.Hide();
        sprite.AnimationFinished += attackFinished;

        _cooldown.Stop();
        _cooldown.OneShot = true;
        _cooldown.ProcessCallback = Timer.TimerProcessCallback.Physics;

        if (DEBUG)
            GD.Print($"{WeaponName}: ready, cooldown {AttackDuration:0.##}s.");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsInstanceValid(Wielder) && Wielder.Alive)
            attack(Wielder._currentStrength, Wielder);
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (IsAttacking || _cooldown == null || !_cooldown.IsStopped() ||
            AttackRegion == null || sprite == null ||
            !IsInstanceValid(wielder) || !wielder.Alive)
        {
            return;
        }

        updateFaceDirection(wielder.CurrentDirection);

        // Let physics refresh overlaps after rotating or resizing hitboxes.
        if (_facingChanged)
        {
            _facingChanged = false;
            return;
        }

        _targets.Clear();
        CollectTargets(AttackRegion, wielder);

        if (IsInstanceValid(_secondRegion))
            CollectTargets(_secondRegion, wielder);

        if (_targets.Count == 0)
            return;

        int swingDamage = Mathf.Max(0, Mathf.RoundToInt(
            Damage + damageBonus * StrengthMultiplier));

        IsAttacking = true;
        _cooldown.Start(Mathf.Max(0.1f, AttackDuration));

        AttackSFX?.Play();
        PlaySwing(sprite);

        if (IsInstanceValid(_secondSprite))
            PlaySwing(_secondSprite);

        // Overlapping strikes damage each enemy only once per swing.
        foreach (EnemyTemplate enemy in _targets)
        {
            if (IsInstanceValid(enemy) &&
                enemy.Alive && !enemy.IsQueuedForDeletion())
            {
                enemy.TakeDamage(swingDamage, MyAttackType, wielder);
            }
        }
    }

    private void CollectTargets(Area2D region, CharacterTemplate wielder)
    {
        foreach (Node2D body in region.GetOverlappingBodies())
        {
            if (!IsInstanceValid(body) ||
                body is not EnemyTemplate enemy ||
                !enemy.Alive || enemy.IsQueuedForDeletion() ||
                enemy.MyTeam == wielder.MyTeam)
            {
                continue;
            }

            _targets.Add(enemy);
        }
    }

    private void PlaySwing(AnimatedSprite2D slash)
    {
        slash.Stop();
        slash.Show();
        slash.Play("attack", _swingSpeed);
    }

    public override void attackFinished()
    {
        sprite.Hide();

        if (IsInstanceValid(_secondSprite))
            _secondSprite.Hide();

        // Another swing also requires the cooldown timer to finish.
        IsAttacking = false;
    }

    public override void updateFaceDirection(FacingDirection facingDirection)
    {
        // Keep the current swing pointed where it started.
        if (IsAttacking || AttackRegion == null)
            return;

        float angle = facingDirection switch
        {
            FacingDirection.DOWN => Mathf.Pi / 2f,
            FacingDirection.LEFT => Mathf.Pi,
            FacingDirection.UP => -Mathf.Pi / 2f,
            _ => 0f
        };

        if (Mathf.IsEqualApprox(angle, _facingAngle))
            return;

        _facingAngle = angle;
        AttackRegion.Position = _rightOffset.Rotated(angle);
        AttackRegion.Rotation = _rightRotation + angle;

        if (IsInstanceValid(_secondRegion))
            UpdateSecondRegion();

        _facingChanged = true;
    }

    private void UpdateSecondRegion()
    {
        _secondRegion.Position = -AttackRegion.Position;
        _secondRegion.Rotation = AttackRegion.Rotation + Mathf.Pi;
    }
}