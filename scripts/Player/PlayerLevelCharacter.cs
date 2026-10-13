using Godot;
using System.Collections.Generic;

namespace PawsofInferno.scripts;

public partial class PlayerLevelCharacter : LevelCharacter
{
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] public Weapon[] MyWeapons = new Weapon[3];
	
	//PRIVATE FIELDS
	private int _currentLvl;
	private int _strength;
	
	private float _currentXP;
	[Export] private float _runningSpeed = 600f;
	private bool _running;
	private FacingDirection _currentDirection;
	
	//CONSTANTS
	private const int MAX_LEVEL = 100;
	
	public PlayerLevelCharacter()
	{
		// Initialize base attributes for the player character.
		EntityName = "Player";
		Description = "Player character description.";
	}

	//ENUMS
	
	// INITIALIZES, UPDATES ONLY ONCE
	// Sets starting strength, health, alive flag, and caches the hitbox's base offset.
	public override void _Ready()
	{
		_strength = 20;
		CurrentHealth = MaxHealth;
		Alive = true;
		AddChild(damageTimer);
	}
	
	// UPDATES EVERY FRAME
	// Starts an attack on input, then handles movement.
	public override void _PhysicsProcess(double _delta)
	{
		if (!Alive)
		{
			return;
		}
		
		//if not taking damage, do walk animations
		if (damageTimer.TimeLeft <= 0)
		{
			playWalkAnimation(Velocity);
		}
		
		processMovement();
		MoveAndSlide();
	}


	//MOVEMENT
	// Reads input and sets velocity; while attacking, stands still and runs the attack check.
	public void processMovement()
	{
		Vector2 direction = Input.GetVector("left", "right", "up", "down");
		_running = Input.IsActionPressed("sprint");
	
		Velocity = direction * (_running ? _runningSpeed : MovementSpeed);
	}

	//ANIMATION
	// Updates facing from input and plays idle / walk / run animation.
	public void playWalkAnimation(Vector2 dir)
	{
		updateFacing(dir);
		if (dir.Length() == 0)
		{
			animatedSprite2D.Play( getIdleAnimation(_currentDirection));
		}
		else
		{
			var anim = _running ? getRunAnimation(_currentDirection) : getWalkAnimation(_currentDirection);
			animatedSprite2D.Play(anim);
		}
	}

	// Picks facing from the dominant axis; keeps the last facing when standing still. +Y is DOWN in Godot 2D.
	private void updateFacing(Vector2 dir)
	{
		if (dir == Vector2.Zero) return;

		if (Mathf.Abs(dir.X) >= Mathf.Abs(dir.Y))
		{
			_currentDirection = dir.X > 0 ? FacingDirection.RIGHT : FacingDirection.LEFT;
		}
		else
		{
			_currentDirection = dir.Y > 0 ? FacingDirection.DOWN : FacingDirection.UP;
		}
		
		foreach (Weapon weapon in MyWeapons)
		{
			if (IsInstanceValid(weapon))
			{
				weapon.updateFaceDirection(_currentDirection);
			}
			
		}
		
	}

	// HEALTH

	public bool isAlive()
	{
		if (CurrentHealth > 0)
		{
			return true;
		}

		return false;
	}

	// Restores health, capped at MAX_HEALTH.
	public void heal(int amount)
	{
		if (CurrentHealth + amount >= MaxHealth)
		{
			CurrentHealth = MaxHealth;
			GD.Print("Max Health Reached - PLAYER");
		}
		else
		{
			GD.Print("healing - PLAYER " + amount);
			CurrentHealth += amount;
		}
		
	}

	// Subtracts health by damage type; kills the player if health would reach 0. Ignored if already dead.
	public override bool TakeDamage(int amount, AttackType  type)
	{
		if (!Alive || damageTimer.TimeLeft > 0) return false;

		if (CurrentHealth - amount <= 0)
		{
			killPlayer();
			return false;
		}

		switch (type)
		{
			case AttackType.SWORD:
				GD.Print("sword damaged -PLAYER");
				GD.Print("damaging -PLAYER" + amount);
				CurrentHealth -= amount;
				break;
			case AttackType.ARROW:
				GD.Print("arrow damaged - PLAYER");
				GD.Print("damaging -PLAYER" + amount);
				CurrentHealth -= amount;
				break;
			case AttackType.MAGIC:
				GD.Print("magic damaged - PLAYER");
				GD.Print("damaging - PLAYER " + amount);
				CurrentHealth -= amount;
				break;
			default:
				GD.Print("ERROR - PLAYER");
				break;
		}
		damageTimer.Start(0.5f);
		animatedSprite2D.Play(getHurtAnimation(_currentDirection));
		animatedSprite2D.SetFrame(0);
		return true;
	}
	
	// Marks the player dead and stops movement (game over hook goes here).
	public void killPlayer()
	{
		Alive = false;
		CurrentHealth = 0;
		Velocity = Vector2.Zero;
		animatedSprite2D.Play(getDyingAnimation(_currentDirection));
		GD.Print("killed, Game Over - PLAYER");
		onDied?.Invoke();
	}
	
	//INTERACTIONS
	// Placeholder for item pickup.
	public void pickUpItem()
	{
		GD.Print("Picking up item");
	}

	// Damages each enemy in the hitbox once per attack.
	public void attack()
	{
		foreach (Weapon weapon in MyWeapons)
		{
			if (IsInstanceValid(weapon))
			{
				weapon.attack(_strength, this);
			}
			else continue;
		}
		
	}
	
	private Timer damageTimer = new(){OneShot = true};
}