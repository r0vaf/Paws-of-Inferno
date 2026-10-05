using Godot;
using System.Collections.Generic;

namespace PawsofInferno.scripts;

public partial class PlayerLevelCharacter : LevelCharacter
{
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] public Weapon MyWeapon { get; protected set; }
	
	//PRIVATE FIELDS
	private int _currentLvl;
	private int _strength;
	
	private float _currentXP;
	[Export] private float _runningSpeed = 600f;
	private bool _running;
	private bool _attacking;
	private bool _underAttack;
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
	}
	
	// UPDATES EVERY FRAME
	// Starts an attack on input, then handles movement.
	public override void _PhysicsProcess(double _delta)
	{
		if (!Alive)
		{
			animatedSprite2D.Play(getDyingAnimation(_currentDirection));
			return;
		}

		if (Alive && _underAttack)
		{
			animatedSprite2D.Play(getHurtAnimation(_currentDirection));
		}

		if (Input.IsActionJustPressed("attack") && !_attacking)
		{
			_attacking = true;
			
			animatedSprite2D.Play(getAttackAnimation(_currentDirection));
		}
		processMovement();
		MoveAndSlide();
	}


	//MOVEMENT
	// Reads input and sets velocity; while attacking, stands still and runs the attack check.
	public void processMovement()
	{
		if (_attacking)
		{
			Velocity = Vector2.Zero;
			attack();
			return;
		}
	
		Vector2 direction = Input.GetVector("left", "right", "up", "down");
		_running = Input.IsActionPressed("sprint");
	
		Velocity = direction * (_running ? _runningSpeed : MovementSpeed);
		playWalkAnimation(direction);
		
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
		
		if (IsInstanceValid(MyWeapon))
		{
			MyWeapon.updateFaceDirection(_currentDirection);
		}
	}

	// HEALTH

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
		if (!Alive) return true;

		if (CurrentHealth - amount <= 0)
		{
			killPlayer();
		}
		else
		{
			
			switch (type)
			{
				case AttackType.SWORD:
					GD.Print("sword damaged -PLAYER");
					GD.Print("damaging -PLAYER" + amount);
					CurrentHealth -= amount;
					_underAttack = true;
					break;
				case AttackType.ARROW:
					GD.Print("arrow damaged - PLAYER");
					GD.Print("damaging -PLAYER" + amount);
					CurrentHealth -= amount;
					_underAttack = true;
					break;
				case AttackType.MAGIC:
					GD.Print("magic damaged - PLAYER");
					GD.Print("damaging - PLAYER " + amount);
					CurrentHealth -= amount;
					_underAttack = true;
					break;
				default:
					GD.Print("ERROR - PLAYER");
					break;
			}
		}

		return false;
	}
	
	// Marks the player dead and stops movement (game over hook goes here).
	public void killPlayer()
	{
		Alive = false;
		CurrentHealth = 0;
		Velocity = Vector2.Zero;
		GD.Print("killed, Game Over - PLAYER");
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
		if (IsInstanceValid(MyWeapon))
		{
			MyWeapon.attack(_strength, this);
		}
	}
	
	// Ends the attack and resets the hit list; meant to be called when the attack animation finishes.
	public void attackDone()
	{
		_attacking = false;
		if (IsInstanceValid(MyWeapon))
		{
			MyWeapon.attackFinished();
		}
	}
}