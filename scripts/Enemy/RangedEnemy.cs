namespace PawsofInferno.scripts;

using Godot;

public partial class RangedEnemy : EnemyTemplate
{

    [Export] private float projectileSpeed = 400f;
    [Export] private float projectileLifetime = 3f;
    private readonly Timer attackTimer = new() { OneShot = true };


    // ----- CLASS VARIABLES -----
    [ExportGroup("Imports")]
    [Export] AnimatedSprite2D animatedSprite2D;
    [Export] private PackedScene projectileScene;

    private PlayerCharacter playerCharacter;

    private const int FireballReleaseFrame = 3;
    private Vector2 _pendingShotDirection;

    // ----- GODOT OVERRIDES -----

    public override void _Ready()
    {
        base._Ready();

        animatedSprite2D.FrameChanged += OnAttackFrameChanged;

        _currentMaxHealth = BaseHealth;
        _currentHealth = _currentMaxHealth;
        MyTeam = Team.ENEMIES;

        _currentStrength = BaseStrength;
        AddChild(attackTimer);
        attackTimer.Timeout += attackDone;

        _currentMovementSpeed = BaseMovementSpeed;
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

        _attacking = GlobalPosition.DistanceTo(playerCharacter.GlobalPosition) <= attackRange;

        Vector2 direction = followTarget(delta, playerCharacter);
        processMovement(delta, direction);
    }

    // ----- CHARACTER TEMPLATE OVERRIDES -----
    public override bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null)
    {
        if (!Alive)
            return false;

        if (_currentHealth - damage <= 0)
        {
            killEnemy(attacker);
            return true;
        }
        else if (enemyWeakness == AttackType.NONE)
        {
            GD.Print("ENEMY | Has no weakness");
            GD.Print("ENEMY | Taking damage: " + damage);
            _currentHealth -= damage;
        }
        else if (damageType == enemyWeakness)
        {
            GD.Print("ENEMY | Weak to attack type: " + damageType);
            GD.Print("ENEMY | Taking damage: " + damage);
            _currentHealth -= (int)(damage * 1.2);
        }
        else if (damageType == enemyResistance)
        {
            GD.Print("ENEMY | Resistant to attack type: " + damageType);
            GD.Print("ENEMY | Taking damage: " + damage);
            _currentHealth -= (int)(damage * 0.8);
        }
        else
        {
            GD.Print("ENEMY | Default case for attack type: " + damageType);
            GD.Print("ENEMY | Taking damage: " + damage);
            _currentHealth -= damage;
        }

        animatedSprite2D.Play(getHurtAnimation(_currentFacingDirection));
        animatedSprite2D.SetFrame(0);
        return true;
    }

    public override void RegisterKill(CharacterTemplate other)
    {
        return;
    }

    public void processMovement(double delta, Vector2 direction)
    {
        // Face the player even when standing still in firing range.
        UpdateFacingDirection(playerCharacter.GlobalPosition - GlobalPosition);

        if (_attacking)
            attack();

        Velocity = direction * _currentMovementSpeed;
        MoveAndSlide();
        PlayMovementAnimation(direction);
    }

    // ----- ENEMY TEMPLATE OVERRIDES -----
    public override Vector2 followTarget(double delta, Node2D target)
    {
        if (!IsInstanceValid(target))
            return Vector2.Zero;

        Vector2 toTarget = target.GlobalPosition - GlobalPosition;

        // Stop chasing once the target is in firing range.
        if (toTarget.Length() <= attackRange)
            return Vector2.Zero;

        return toTarget.Normalized();
    }

    public override void attack()
    {
        if (!Alive || !IsInstanceValid(playerCharacter) || !playerCharacter.Alive ||
            !attackTimer.IsStopped() || projectileScene == null ||
            _pendingShotDirection != Vector2.Zero)
        {
            return;
        }

        Vector2 toPlayer = playerCharacter.GlobalPosition - GlobalPosition;
        if (toPlayer.Length() > attackRange || toPlayer == Vector2.Zero)
            return;

        PlayAttackAnimation();
        _pendingShotDirection = toPlayer.Normalized();
        attackTimer.Start(Mathf.Max(0.1, reloadTime));
    }

    private void OnAttackFrameChanged()
    {
        if (!Alive || _pendingShotDirection == Vector2.Zero ||
            animatedSprite2D.Frame != FireballReleaseFrame)
        {
            return;
        }

        Vector2 shotDirection = _pendingShotDirection;
        _pendingShotDirection = Vector2.Zero;

        var projectile = projectileScene.Instantiate<ProjectileTemplate>();
        projectile.Shooter = this;
        projectile.Damage = _currentStrength;
        projectile.LifeTime = projectileLifetime;
        projectile.Velocity = shotDirection * projectileSpeed;

        GetTree().CurrentScene.AddChild(projectile);
        projectile.GlobalPosition = GlobalPosition;
    }

    public override void attackDone()
    {
        _attacking = false;
    }

    public override void killEnemy(CharacterTemplate attacker = null)
    {
		Alive = false;
		_currentHealth = 0;
		GD.Print("ENEMY | Killed by: " + (attacker != null ? attacker.EntityName : "Unknown"));
		onDied?.Invoke();

		// Sending an event to the player that an enemy has been killed.
		// This will be used for puzzles and exp tracking. - Matthew Houle [0461754]
		attacker?.RegisterKill(this);

		// calls function in PlayerCharacter to gain XP when an enemy is killed. - AL
		PlayerCharacter.Instance.GainXP(XPValue);

		SetDeferred("collision_layer", 0);

        animatedSprite2D.AnimationFinished += () =>
        {
            rollForDrop();
            QueueFree();
        };
        animatedSprite2D.Play(getDyingAnimation(_currentFacingDirection));
    }
}