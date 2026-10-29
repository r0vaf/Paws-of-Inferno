namespace PawsofInferno.scripts;

using Godot;
using System.Collections.Generic;

public partial class PlayerCharacter : CharacterTemplate
{

    // CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
    [ExportGroup ("Imports")]
    [Export] AnimatedSprite2D animatedSprite2D;
	[Export] public Weapon[] MyWeapons = new Weapon[3];

    // Player Leveling Attributes
    private int _currentLevel;
    private float _currentXP;

    // Adds Running Speed to the Stats group in the Godot editor, 
    // allowing it to be set in the inspector.
    [ExportGroup ("Stats")]
    [Export] protected float _baseRunningSpeed = 600f;
    private float _currentRunningSpeed;
    private bool _isRunning;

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

        AddChild(damageTimer);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Alive)
        { return; }

        // If not taking damage, play walk animations based on velocity.
        if (damageTimer.TimeLeft <= 0)
        { playerWalkAnimation(Velocity); }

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
    public void playerWalkAnimation(Vector2 dir)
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
		
		foreach (Weapon weapon in MyWeapons)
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
		if (_currentHealth + amount >= MaxHealth)
		{
			_currentHealth = _currentMaxHealth;
			GD.Print("Max Health Reached - PLAYER");
		}
		else
		{
			GD.Print("healing - PLAYER " + amount);
			_currentHealth += amount;
		}
		
	}

    public bool TakeDamage(int amount, AttackType  type, LevelCharacter attacker = null)
	{
		if (!Alive || damageTimer.TimeLeft > 0) return false;

		if (_currentHealth - amount <= 0)
		{
			killPlayer(attacker);
			return false;
		}

        // Checks the damage type and subtracts health accordingly. 
		switch (type)
		{
			case AttackType.SWORD:
				GD.Print("sword damaged -PLAYER");
				GD.Print("damaging -PLAYER" + amount);
				_currentHealth -= amount;
				break;
			case AttackType.ARROW:
				GD.Print("arrow damaged - PLAYER");
				GD.Print("damaging -PLAYER" + amount);
				_currentHealth -= amount;
				break;
			case AttackType.MAGIC:
				GD.Print("magic damaged - PLAYER");
				GD.Print("damaging - PLAYER " + amount);
				_currentHealth -= amount;
				break;
			default:
				GD.Print("ERROR - PLAYER");
				break;
		}

        // HONESTLY, I DON'T THINK WE NEED TO CHANGE THE DAMAGE BASED ON TYPE.
        // I THINK THIS IS SOMETHING THAT SHOULD ONLY AFFECT THE ENEMY, NOT THE PLAYER.
        // - MATTHEW HOULE

        // Starts the damage timer and plays the hurt animation.
		damageTimer.Start(0.5f);
		animatedSprite2D.Play(getHurtAnimation(CurrentDirection));
		animatedSprite2D.SetFrame(0);
		return true;
	}

    // INTERACTIONS
    // Placeholder for item pickup.
    public void pickupItem(Item item)
    {
        GD.Print("Picked up item: " + item.ItemName);
    }

    // Damages each enemy
    public void attack()
    {
        foreach (Weapon weapon in MyWeapons)
        {
            if (IsInstanceValid(weapon))
            { weapon.attack(_currentStrength, this); } else continue;
        }
    }

    public void RegisterKill(CharacterTemplate other)
    {
        // We can put EXP gain logic here.

		// Sending signal to the puzzles that require enemies to be killed.
		base.onKilledOtherCharacter(other);

		// - Matthew Houle [0461754]
    }

    private Timer damageTimer = new()(OneShot = true);
}