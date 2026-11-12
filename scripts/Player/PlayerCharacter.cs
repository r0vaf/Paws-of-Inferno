namespace PawsofInferno.scripts;

using System;
using System.Linq;
using Godot;


public partial class PlayerCharacter : CharacterTemplate
{

    // CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
    [ExportGroup ("Imports")]
    [Export] AnimatedSprite2D animatedSprite2D;
	[Export] public WeaponTemplate[] MyWeapons = new WeaponTemplate[3];
	
    // Player Leveling Attributes
    public int _currentLevel { get; private set; } = 0; // Current level of the player
    public int  MaxLevel { get; private set; } = 100; //
    public float _currentXP { get; private set; } = 0f; // Current XP the player has
    public float _currentMaxXP { get; private set; } = 100f; // Default XP needed for leveling up
    public float XPMULTIPLIER { get; private set; } = 1.5f; // Multiplier for XP needed for next level
    //
    // // Health
    // public int _currentHealth { get; private set; }

    // Adds Running Speed to the Stats group in the Godot editor, 
    // allowing it to be set in the inspector.
    [ExportGroup ("Stats")]
    [Export] protected float _baseRunningSpeed = 600f;
    private float _currentRunningSpeed;
    private bool _isRunning;
    
    // static player instance to allow other scripts to access the player character without needing to find it in the scene tree. - AL
    public static PlayerCharacter Instance { get; private set; }
    
    // Signal initialization for updating the UI
    [Signal]
    public delegate void HealthChangedEventHandler(int current);
    [Signal]
    public delegate void XPChangedEventHandler(float current);
    [Signal]
    public delegate void LevelChangedEventHandler(int current);
	
    // No contructor Needed as the exported fields are initialized in the Godot editor.

    // INITIALIZES, UPDATES ONLY ONCE
    // Sets starting strength, health, alive flag, and caches the hitbox's base offset
    public override void _Ready()
    {
        // Initialize base attributes for the player character.
        _currentRunningSpeed = _baseRunningSpeed;

        _currentMaxHealth = BaseHealth;
        _currentHealth = _currentMaxHealth;
        Alive = true;

        _currentStrength = BaseStrength;

		MyTeam = Team.PLAYER;

        AddChild(damageTimer);
        // static instance of the player character initialization for easy access from other scripts. - AL
        Instance = this;
        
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

        // cleaned out the redundant code for damage types calculations
        // Anna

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

    public void GainXP(float amount)
    {
        // Here it is, assuming that the player gains the full XP value of the enemy killed. - AL
        _currentXP += amount;
        GD.Print("PLAYER | Gained XP: " + amount);
        EmitSignal(SignalName.XPChanged, _currentXP);
    }

    // Levels up the player if they have enough XP, and emits a signal to update the UI. - AL
    public void LevelUp()
    {
        if(_currentLevel >= MaxLevel) { return; } // Check if the player has reached the max level
        if (_currentXP < _currentMaxXP) { return; } // Check if the player has enough XP to level up
        _currentXP -= _currentMaxXP; // Subtract the XP needed for leveling up
        _currentLevel++;
        _currentMaxXP *= XPMULTIPLIER; // Increase the XP needed for the next level 
        GD.Print("PLAYER | Leveled Up! New Level: " + _currentLevel);
        EmitSignal(SignalName.LevelChanged, _currentLevel);
    }

    public override void RegisterKill(CharacterTemplate other)
    {
        // We can put EXP gain logic here.
        

		// Sending signal to the puzzles that require enemies to be killed.
		onKilledOtherCharacter(other);

		// - Matthew Houle [0461754]
    }

    private Timer damageTimer = new() {OneShot = true};
}