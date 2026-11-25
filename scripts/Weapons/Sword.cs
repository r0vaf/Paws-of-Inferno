namespace PawsofInferno.scripts;

using System.Collections.Generic;
using Godot;

public partial class Sword : WeaponTemplate
{

    [ExportGroup("Stat Increases")]
    [Export] private float SizeMultiplier = 1.15f;
    [Export] private float SpeedMultiplier = 1.2f;
    [Export] private int DamageIncrease = 5;

    [ExportGroup("Imports")]
    [Export] private AudioStreamPlayer AttackSFX;
    [Export] private Area2D AttackRegion;
    [Export] private AnimatedSprite2D sprite;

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
        _rightOffset = AttackRegion.Position;
        _rightRotation = AttackRegion.Rotation;
        sprite.Stop();
        sprite.Hide();
        sprite.AnimationFinished += attackFinished;
    }

    public override void _PhysicsProcess(double delta)
    {
        CharacterTemplate wielder = Wielder ?? GetParent() as CharacterTemplate;

        if (IsInstanceValid(wielder) && wielder.Alive)
            attack(wielder._currentStrength, wielder);
    }

    public override void attack(int damageBonus, CharacterTemplate wielder)
    {
        if (IsAttacking)
            return;

        updateFaceDirection(wielder.CurrentDirection);

        // Give physics a tick to refresh overlaps after moving a hitbox.
        if (_facingChanged)
        {
            _facingChanged = false;
            return;
        }

        _targets.Clear();
        CollectTargets(AttackRegion);

        if (IsInstanceValid(_secondRegion))
            CollectTargets(_secondRegion);

        if (_targets.Count == 0)
            return;

        IsAttacking = true;
        AttackSFX?.Play();
        PlaySwing(sprite);

        if (IsInstanceValid(_secondSprite))
            PlaySwing(_secondSprite);

        foreach (EnemyTemplate enemy in _targets)
        {
            if (IsInstanceValid(enemy) && enemy.Alive)
                enemy.TakeDamage(Damage + damageBonus, AttackType.SWORD, wielder);
        }
    }

    private void CollectTargets(Area2D region)
    {
        foreach (Node2D body in region.GetOverlappingBodies())
        {
            if (body is EnemyTemplate enemy && enemy.Alive)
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
        _secondSprite?.Hide();
        IsAttacking = false;
    }

    public override void updateFaceDirection(FacingDirection facingDirection)
    {
        // Keep each swing pointed where it started.
        if (IsAttacking)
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
                _swingSpeed *= SpeedMultiplier;
                break;

            case 5:
                _secondRegion = (Area2D)AttackRegion.Duplicate(0);
                _secondRegion.Name = "SecondStrike";
                _secondSprite = _secondRegion.GetNode<AnimatedSprite2D>(AttackRegion.GetPathTo(sprite));
                _secondSprite.Autoplay = "";
                _secondSprite.Stop();
                _secondSprite.Hide();
                UpdateSecondRegion();
                AddChild(_secondRegion);
                _facingChanged = true;
                break;
        }

        return true;
    }
}
