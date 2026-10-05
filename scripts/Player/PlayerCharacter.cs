using Godot;
using System.Collections.Generic;

namespace PawsofInferno.scripts;

public partial class PlayerCharacter : CustomEntity
{
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] Area2D hitbox;
	
	//PRIVATE FIELDS

	private int _currentLvl;
	private int _strength;
	private int _currentDamage;
	
	private float _currentXP;
	private float _runningSpeed = 600f;
	private bool _running;
	private bool _attacking;
	private FacingDirection _currentDirection;
	private Vector2 _hitboxOffset;
	private List<Node2D> _attackedBodies = new List<Node2D>();
	
	//CONSTANTS
	private const int MAX_LEVEL = 100;
	
	public PlayerCharacter()
	{
		// Initialize base attributes for the player character.
		_name = "Player";
		_description = "Player character description.";

		_maxHealth = 10;
		_movementSpeed = 300.0f;
	}

	//ENUMS
	public enum AttackType
	{
		SWORD,
		ARROW,
		MAGIC
	}
	public enum DamageType
	{
		SWORD,
		ARROW,
		MAGIC
	}
	public enum FacingDirection
	{
		UP,
		DOWN,
		LEFT,
		RIGHT
	}
	
	// INITIALIZES, UPDATES ONLY ONCE
	// Sets starting strength, health, alive flag, and caches the hitbox's base offset.
	public override void _Ready()
	{
		_strength = 20;
		_currentHealth = _maxHealth;
		_alive = true;
		_hitboxOffset = hitbox.Position;
	}
	
	// UPDATES EVERY FRAME
	// Starts an attack on input, then handles movement.
	public override void _PhysicsProcess(double _delta)
	{
		if (!_alive)
		{
			animatedSprite2D.Play(getDyingAnimation(_currentDirection));
			return;
		}

		if (_alive && _underAttack)
		{
			animatedSprite2D.Play(getHurtAnimation(_currentDirection));
			return;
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
		updateHitboxOffset();
		_running = Input.IsActionPressed("sprint");
	
		Velocity = direction * (_running ? _runningSpeed : _movementSpeed);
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
	}

	// HEALTH

	// Restores health, capped at MAX_HEALTH.
	public void heal(int amount)
	{
		if (_currentHealth + amount >= _maxHealth)
		{
			_currentHealth = _maxHealth;
			GD.Print("Max Health Reached - PLAYER");
		}
		else
		{
			GD.Print("healing - PLAYER " + amount);
			_currentHealth += amount;
		}
		
	}

	// Subtracts health by damage type; kills the player if health would reach 0. Ignored if already dead.
	public void takeDamage(int amount, DamageType  type)
	{
		if (!_alive) return;

		if (_currentHealth - amount <= 0)
		{
			killPlayer();
		}
		else
		{
			
			switch (type)
			{
				case DamageType.SWORD:
					GD.Print("sword damaged -PLAYER");
					GD.Print("damaging -PLAYER" + amount);
					_currentHealth -= amount;
					_underAttack = true;
					break;
				case DamageType.ARROW:
					GD.Print("arrow damaged - PLAYER");
					GD.Print("damaging -PLAYER" + amount);
					_currentHealth -= amount;
					_underAttack = true;
					break;
				case DamageType.MAGIC:
					GD.Print("magic damaged - PLAYER");
					GD.Print("damaging - PLAYER " + amount);
					_currentHealth -= amount;
					_underAttack = true;
					break;
				default:
					GD.Print("ERROR - PLAYER");
					break;
			}
		}
	}
	
	// Marks the player dead and stops movement (game over hook goes here).
	public void killPlayer()
	{
		_alive = false;
		_currentHealth = 0;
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
		foreach( Node2D body in hitbox.GetOverlappingBodies())
		{
			if (body != this && !_attackedBodies.Contains(body) && (body is GenericEnemy e) )
			{
				GD.Print($"ATTACKED {e} - PLAYER");
				e.takeDamage(_strength,DamageType.SWORD);
				_attackedBodies.Add(body);
			}
		}
	}
	
	// Ends the attack and resets the hit list; meant to be called when the attack animation finishes.
	public void attackDone()
	{
		_attacking = false;
		_attackedBodies.Clear();
	}
	
	// HITBOX
	
	// Repositions the hitbox to the side the player is facing.
	public void updateHitboxOffset()
	{
		var x = _hitboxOffset.X;
		var y = _hitboxOffset.Y;

		switch (_currentDirection)
		{
			case FacingDirection.LEFT:
				hitbox.Position = new Vector2(-x, y);
				break;
			case FacingDirection.RIGHT:
				hitbox.Position = new Vector2(x, y);
				break;
			case FacingDirection.UP:
				hitbox.Position = new Vector2(y, -x);
				break;
			case FacingDirection.DOWN:
				hitbox.Position = new Vector2(-y, x);
				break;
		}
	}
}