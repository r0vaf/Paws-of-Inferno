namespace PawsofInferno.scripts;

using System;
using Godot;


public partial class PlayerCharacter : CharacterTemplate
{

    // CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
    [ExportGroup ("Imports")]
    [Export] AnimatedSprite2D animatedSprite2D;
	[Export] public WeaponTemplate[] MyWeapons = new WeaponTemplate[3];
	
    // Player Leveling Attributes
    public int _currentLevel { get; private set; }
    public float _currentXP { get; private set; }
    //
    // // Health
    // public int _currentHealth { get; private set; }

    // Adds Running Speed to the Stats group in the Godot editor, 
    // allowing it to be set in the inspector.
    [ExportGroup ("Stats")]
    [Export] protected float _baseRunningSpeed = 600f;
    private float _currentRunningSpeed;
    private bool _isRunning;
    
    // Signal initialization for updating the UI
    [Signal]
    public delegate void HealthChangedEventHandler(int current);
    [Signal]
    public delegate void XPChangedEventHandler(int current);
	
    // No contructor Needed as the exported fields are initialized in the Godot editor.

    // INITIALIZES, UPDATES ONLY ONCE
    // Sets starting strength, health, alive flag, and caches the hitbox's base offset
    public override void _Ready()
    {
        // Initialize base attributes for the player character.
        _currentLevel = 1;
        _currentXP = 0f;
        _currentRunningSpeed = _baseRunningSpeed;

        _currentMaxHealth = BaseHealth;
        _currentHealth = _currentMaxHealth;
        Alive = true;

        _currentStrength = BaseStrength;

		MyTeam = Team.PLAYER;

        AddChild(damageTimer);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Alive)
        { return; }

        // If not taking damage, play walk animations based on velocity.
        if (damageTimer.TimeLeft <= 0)
        { playWalkAnimation(Velocity); }

        processMovement();
        MoveAndSlide();
    }

    // MOVEMENT
    // Reads input and sets velocity; while attacking, stands still and runs the attack check.
    public void processMovement()
    {
        Vector2 inputVector = Input.GetVector("left", "right", "up", "down");
        _isRunning = Input.IsActionPressed("sprint");

        Velocity = inputVector * (_isRunning ? _currentRunningSpeed : BaseMovementSpeed);
    }

    // ANIMATION
    // Updates facing from input and plays idle / walk / run animation.
    public void playWalkAnimation(Vector2 dir)
	{
		updateFacing(dir);
		if (dir.Length() == 0)
		{ animatedSprite2D.Play( getIdleAnimation(CurrentDirection)); }
		else
		{
			var anim = _isRunning ? getRunAnimation(CurrentDirection) : getWalkAnimation(CurrentDirection);
			animatedSprite2D.Play(anim);
		}
	}

    // Picks facing from the dominant axis; keeps the last facing when standing still. +Y is DOWN in Godot 2D.
	private void updateFacing(Vector2 dir)
	{
		if (dir == Vector2.Zero) return;

		if (Mathf.Abs(dir.X) >= Mathf.Abs(dir.Y))
		{ CurrentDirection = dir.X > 0 ? FacingDirection.RIGHT : FacingDirection.LEFT; }
		else
		{ CurrentDirection = dir.Y > 0 ? FacingDirection.DOWN : FacingDirection.UP; }
		
		foreach (WeaponTemplate weapon in MyWeapons)
		{
			if (IsInstanceValid(weapon))
			{ weapon.updateFaceDirection(CurrentDirection); }	
		}
	}


    // HEALTH
    // public bool isAlive(int subtractHealth = 0)
    // { if (_currentHealth - subtractHealth > 0) { return true; } else { return false; } }

    // Restores health, capped at MAX_HEALTH.
	public void heal(int amount)
	{
        // If the player is not alive, do not heal.
        if (!Alive) {return;}
        
        // If the player is already at max health, do not heal.
		if (_currentHealth + amount >= _currentMaxHealth)
		{
			_currentHealth = _currentMaxHealth;
			GD.Print("Max Health Reached - PLAYER");
		}
		else
		{
			GD.Print("healing - PLAYER " + amount);
			_currentHealth += amount;
			GD.Print("PLAYER | Emitting Signal - Health Changed");
			EmitSignal(SignalName.HealthChanged, _currentHealth);
		}
		
	}

    public override bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null)
	{
		if (!Alive || damageTimer.TimeLeft > 0) return false;

		if (_currentHealth - damage <= 0)
		{
			killPlayer(attacker);
			return false;
		}

		_currentHealth -= damage;
		GD.Print("PLAYER | Emitting Signal - Health Changed");
		EmitSignal(SignalName.HealthChanged, _currentHealth);

  //       // Checks the damage type and subtracts health accordingly. 
		// switch (damageType)
		// {
		// 	case AttackType.MELEE:
		// 		GD.Print("sword damaged - PLAYER");
		// 		GD.Print("damaging -PLAYER" + damage);
		// 		_currentHealth -= damage;
		// 		break;
		// 	case AttackType.RANGED:
		// 		GD.Print("arrow damaged - PLAYER");
		// 		GD.Print("damaging -PLAYER" + damage);
		// 		_currentHealth -= damage;
		// 		break;
		// 	case AttackType.MAGIC:
		// 		GD.Print("magic damaged - PLAYER");
		// 		GD.Print("damaging - PLAYER " + damage);
		// 		_currentHealth -= damage;
		// 		break;
		// 	default:
		// 		GD.Print("ERROR - PLAYER");
		// 		break;
		// }

        // HONESTLY, I DON'T THINK WE NEED TO CHANGE THE DAMAGE BASED ON TYPE.
        // I THINK THIS IS SOMETHING THAT SHOULD ONLY AFFECT THE ENEMY, NOT THE PLAYER.
        // - MATTHEW HOULE

        // Starts the damage timer and plays the hurt animation.
		damageTimer.Start(0.5f);
		animatedSprite2D.Play(getHurtAnimation(CurrentDirection));
		animatedSprite2D.SetFrame(0);
		return true;
	}


    public void killPlayer(CharacterTemplate attacker = null)
	{
		Alive = false;
		_currentHealth = 0;
		Velocity = Vector2.Zero;
		animatedSprite2D.Play(getDyingAnimation(CurrentDirection));
		GD.Print("killed, Game Over - PLAYER");
		if (attacker != null)
		{
			GD.Print($"Killed by {attacker.Name}");
		}
		onDied?.Invoke();
	}

    // INTERACTIONS
    // Placeholder for item pickup.
    // public void pickupItem(Item item)
    // {
    //     GD.Print("Picked up item: " + item.ItemName);
    // }

    // Damages each enemy
    public void attack()
    {
        foreach (WeaponTemplate weapon in MyWeapons)
        {
            if (IsInstanceValid(weapon))
            { weapon.attack(_currentStrength, this); } else continue;
        }
    }

    public override void RegisterKill(CharacterTemplate other)
    {
        // We can put EXP gain logic here.

		// Sending signal to the puzzles that require enemies to be killed.
		base.onKilledOtherCharacter(other);

		// - Matthew Houle [0461754]
    }

    private Timer damageTimer = new() {OneShot = true};
}