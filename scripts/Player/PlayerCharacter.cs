namespace PawsofInferno.scripts;

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;


public partial class PlayerCharacter : CharacterTemplate
{

	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[ExportGroup ("Imports")]
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] public WeaponTemplate[] MyWeapons = new WeaponTemplate[3];
	[Export] private PackedScene[] WeaponPool = Array.Empty<PackedScene>();
	[Export] private Timer _iFrameTimer;

	// Adds Running Speed to the Stats group in the Godot editor, 
	// allowing it to be set in the inspector.
	[ExportGroup ("Stats")]
	[Export] public float iFrameDuration { get; protected set; } = 0.5f;
	[Export] public float _baseRunningSpeed { get; protected set; } = 600f;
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

	public override void _EnterTree()
	{
		Instance = this;
	}
	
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

		// AddChild(damageTimer); // Adding timer to the player character node.
		// static instance of the player character initialization for easy access from other scripts. - AL

		InitializeWeaponPool();

		if (WeaponCount() == 0)
		{
			EmitSignal(SignalName.LevelChanged, _currentLevel);
		}
		
	}

	//Check for level ups every frame
	//We may be able to level up on a frame we did not accept XP
	//This is because if we level up back-to-back, the player needs time -
	// to accept the first level's rewards
	public override void _Process(double delta)
	{
		CheckForLevelUps();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Alive)
		{ return; }

		// If not taking damage, play walk animations based on velocity.
		if (_iFrameTimer.IsStopped())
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
	// Restores health, capped at MAX_HEALTH.
	public void heal(int amount)
	{
		if (!Alive || amount <= 0 || _currentHealth >= _currentMaxHealth)
			return;

		_currentHealth += Mathf.Min(amount, _currentMaxHealth - _currentHealth);
		// Notify the HUD even when healing reaches full health.
		EmitSignal(SignalName.HealthChanged, _currentHealth);
	}

	public override bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null)
	{
		if (!Alive || !_iFrameTimer.IsStopped()) return false;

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
		_iFrameTimer.Start(iFrameDuration);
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
	

	private bool IsWeaponEquipped(WeaponUsageInfo info)
	{
		return info.isAssigned;
	}
	

	public override void RegisterKill(CharacterTemplate other)
	{
		// We can put EXP gain logic here.
		
		// Sending signal to the puzzles that require enemies to be killed.
		onKilledOtherCharacter?.Invoke(other);
		// DO NOT CHANGE THIS LINE OF CODE OTHERWISE ENEMIES BREAK.
		// THIS IS WHERE THE ENEMY FREEZING ON DEATH BUG IS HAPPENING.

		// TESTED, EXP IS WORKING WITH THE FIX AS WELL.

		// - Matthew Houle [0461754]
	}
}
