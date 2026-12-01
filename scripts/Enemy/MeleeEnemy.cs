namespace PawsofInferno.scripts;

using Godot;

public partial class MeleeEnemy : EnemyTemplate
{
    private readonly Timer attackTimer = new() { OneShot = true };

    [ExportGroup("Imports")]
    [Export] AnimatedSprite2D animatedSprite2D;

    private PlayerCharacter playerCharacter;

    public override void _Ready()
    {
        _currentState = State.ROAMING;
        _currentMaxHealth = BaseHealth;
        _currentHealth = _currentMaxHealth;
        _currentStrength = BaseStrength;
        _currentMovementSpeed = BaseMovementSpeed;
        MyTeam = Team.ENEMIES;

        // Each enemy can adjust its animation playback without changing other instances.
        animatedSprite2D.SpriteFrames = (SpriteFrames)animatedSprite2D.SpriteFrames.Duplicate();
        foreach (StringName animation in animatedSprite2D.SpriteFrames.GetAnimationNames())
        {
            string name = animation.ToString();
            if (name.StartsWith("hurt_") || name.StartsWith("dying_") ||
                name.StartsWith("attack_"))
                animatedSprite2D.SpriteFrames.SetAnimationLoopMode(animation, SpriteFrames.LoopMode.None);
        }
        animatedSprite2D.AnimationFinished += OnAnimationFinished;

        AddChild(attackTimer);
        attackTimer.Timeout += attackDone;
        playerCharacter = GetTree().GetFirstNodeInGroup("Player") as PlayerCharacter;
    }

    public override void _Process(double delta)
    {
        if (Alive)
            despawnIfOutOfRange();
            
        if (!Alive || !IsInstanceValid(playerCharacter) || !playerCharacter.Alive)
        {
            Velocity = Vector2.Zero;
            _attacking = false;
            return;
        }

        Vector2 direction = followTarget(delta, playerCharacter);
        _attacking = GlobalPosition.DistanceTo(playerCharacter.GlobalPosition) <= attackRange;
        processMovement(delta, direction);
    }

    public void processMovement(double delta, Vector2 direction)
    {
        if (!Alive)
            return;

        if (_attacking)
            attack();

        Velocity = direction * _currentMovementSpeed;
        MoveAndSlide();
        playWalkAnimation(direction);
    }

    private bool IsActionAnimationPlaying()
    {
        string animation = animatedSprite2D.Animation.ToString();
        return animatedSprite2D.IsPlaying() &&
            (animation.StartsWith("hurt_") || animation.StartsWith("attack_"));
    }

    public void playWalkAnimation(Vector2 direction)
    {
        if (!Alive || IsActionAnimationPlaying())
            return;

        updateFacingDirection(direction);
        string animation = getRunAnimation(_currentFacingDirection);

        if (direction != Vector2.Zero)
        {
            animatedSprite2D.Play(animation);
        }
        else
        {
            animatedSprite2D.Stop();
            animatedSprite2D.Animation = animation;
            animatedSprite2D.Frame = 0;
        }
    }

    public void updateFacingDirection(Vector2 direction)
    {
        if (direction == Vector2.Zero || IsActionAnimationPlaying())
            return;

        if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
            _currentFacingDirection = direction.X > 0 ? FacingDirection.RIGHT : FacingDirection.LEFT;
        else
            _currentFacingDirection = direction.Y > 0 ? FacingDirection.DOWN : FacingDirection.UP;
    }

    public override bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null)
    {
        if (!Alive)
            return false;

        int appliedDamage = damage;
        if (enemyWeakness != AttackType.NONE)
        {
            if (damageType == enemyWeakness)
                appliedDamage = (int)(damage * 1.2f);
            else if (damageType == enemyResistance)
                appliedDamage = (int)(damage * 0.8f);
        }

        // Test for death after applying resistance or weakness.
        _currentHealth -= appliedDamage;
        if (_currentHealth <= 0)
        {
            killEnemy(attacker);
            return true;
        }

        animatedSprite2D.Stop();
        animatedSprite2D.Play(getHurtAnimation(_currentFacingDirection));
        return true;
    }

    public override void RegisterKill(CharacterTemplate other) { }

    public override void killEnemy(CharacterTemplate attacker = null)
    {
        if (!Alive)
            return;

        Alive = false;
        _currentHealth = 0;
        Velocity = Vector2.Zero;
        _attacking = false;
        attackTimer.Stop();

        SetDeferred("collision_layer", 0);
        SetDeferred("collision_mask", 0);

        // Start the death animation before notifying puzzles or granting XP.
        animatedSprite2D.Stop();
        animatedSprite2D.Play(getDyingAnimation(_currentFacingDirection));

        onDied?.Invoke();
        attacker?.RegisterKill(this);

        if (IsInstanceValid(PlayerCharacter.Instance))
            PlayerCharacter.Instance.GainXP(XPValue);
    }

    private void OnAnimationFinished()
    {
        if (!Alive && animatedSprite2D.Animation.ToString().StartsWith("dying_"))
        {
            rollForDrop();
            QueueFree();
        }
    }

    public override void attack()
    {
        if (!Alive || !IsInstanceValid(playerCharacter) || !playerCharacter.Alive ||
            !attackTimer.IsStopped())
            return;

        // Hurt is visual feedback: repeated damage must not prevent retaliation.
        if (animatedSprite2D.IsPlaying() &&
            animatedSprite2D.Animation.ToString().StartsWith("attack_"))
            return;

        if (GlobalPosition.DistanceTo(playerCharacter.GlobalPosition) > attackRange)
        {
            _attacking = false;
            return;
        }

        string animation = getAttackAnimation(_currentFacingDirection);
        if (animatedSprite2D.SpriteFrames.HasAnimation(animation))
        {
            animatedSprite2D.Stop();
            animatedSprite2D.Play(animation);
        }

        attackTimer.Start(Mathf.Max(0.1, reloadTime));
        playerCharacter.TakeDamage(_currentStrength, AttackType.MELEE, this);
    }

    public override Vector2 followTarget(double delta, Node2D target)
    {
        Vector2 direction = (target.GlobalPosition - GlobalPosition).Normalized();
        updateFacingDirection(direction);
        return direction;
    }

    public override void attackDone()
    {
        _attacking = false;
    }
}

