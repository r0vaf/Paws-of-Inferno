namespace PawsofInferno.scripts;
using Godot;
using System.Collections.Generic;

public partial class GenericEnemy: CustomEntity
{
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] Area2D hitbox;
	[Export] Area2D sight;
	
	//PRIVATE FIELDS
	// private int _currentHealth; // Moved to CustomEntity
	private int _currentLvl;
	private float _currentDamage;
	private bool _attacking;
	// private bool _alive; // Moved to CustomEntity
	
	private Vector2 _targetPosition;
	private PlayerCharacter.FacingDirection _currentDirection;
	private Vector2 _hitboxOffset;
	private List<Node2D> _attackedBodies = new List<Node2D>();
	private State _currentState;
	protected AttackType _attackType;
	
	//CONSTANTS
	private const int MAX_LEVEL = 100;

	public GenericEnemy()
	{
		_name = "Generic Enemy";
		_description = "A generic enemy description.";

		_maxHealth = 100;
	}

	private enum State
	{
		ROAMING,
		FOLLOWING,		
		ATTACKING,
		FLEEING,
		HEALING
	}
	
	public enum AttackType
	{
		SWORD,
		ARROW,
		MAGIC
	}
	
	
	// INITIALIZES, UPDATES ONLY ONCE
	// Sets starting values
	public override void _Ready()
	{
		_movementSpeed = 100.0f;
		_currentState = State.ROAMING;
		// _maxHealth = MAX_HEALTH; // Already set in constructor
		_currentHealth = _maxHealth;
		_alive = true;
		_currentLvl = 1;
		_hitboxOffset = hitbox.Position;
	}
	
	// UPDATES EVERY FRAME
	// Chases the player if visible (starting the attack state on first sight), then moves.
	public override void _PhysicsProcess(double delta)
	{
		if (!_alive) return;

		Vector2 vector = new Vector2();
		if (isPlayerVisible(out var body))
		{
			vector = followTarget(delta, body);
			if (!_attacking)
			{
				_attacking = true;
				animatedSprite2D.Play(getRunAnimation(_currentDirection));
			}
		}
		processMovement(delta, vector);
	}


	//MOVEMENT
	// Applies movement for the frame: runs attack check, syncs hitbox, sets velocity, animates, moves.
	public void processMovement(double delta, Vector2 inputDirection)
	{
		if (_attacking)
		{
			attack(_attackType);
		}
		
		updateHitboxOffset();
		
		var velocity = inputDirection *  _movementSpeed;
	
		Velocity = velocity; 
		playWalkAnimation(inputDirection);
		// GD.Print(inputDirection + " - ENEMY");
		MoveAndSlide();
	}

	//ANIMATION
	// Updates facing from the movement direction and plays the matching run animation.
	public void playWalkAnimation(Vector2 dir)
	{
		updateFacing(dir);
		animatedSprite2D.Play(getRunAnimation(_currentDirection));
	}

	// Picks facing from the dominant axis. +Y is DOWN in Godot 2D.
	private void updateFacing(Vector2 dir)
	{
		if (dir == Vector2.Zero) return;

		if (Mathf.Abs(dir.X) >= Mathf.Abs(dir.Y))
		{
			_currentDirection = dir.X > 0 ? PlayerCharacter.FacingDirection.RIGHT : PlayerCharacter.FacingDirection.LEFT;
		}
		else
		{
			_currentDirection = dir.Y > 0 ? PlayerCharacter.FacingDirection.DOWN : PlayerCharacter.FacingDirection.UP;
		}
	}
	
	// SIGHT
	// Returns true (and outputs the player) if a PlayerCharacter is inside the sight area.
	public bool isPlayerVisible(out PlayerCharacter c)
	{
		foreach( Node2D body in sight.GetOverlappingBodies() )
		{
			if (body != this && (body is PlayerCharacter e))
			{
				c = e;
				return true; 
			}
		}
		c = null;
		return false;
	}
	

	// HEALTH

	// Restores health, capped at MAX_HEALTH.
	public void heal(int amount)
	{
		if (_currentHealth + amount >= _maxHealth)
		{
			_currentHealth = _maxHealth;
			GD.Print("Max Health Reached - ENEMY");
		}
		else
		{
			GD.Print("healing ENEMY" + amount);
			_currentHealth += amount;
		}
		
	}

	// Subtracts health by damage type; kills the enemy if health would reach 0. Ignored if already dead.
	public void takeDamage(int amount, PlayerCharacter.DamageType  type)
	{
		if (!_alive) return;

		if (_currentHealth - amount <= 0)
		{
			killEnemy();
		}
		else
		{
			switch (type)
			{
				case PlayerCharacter.DamageType.SWORD:
					GD.Print("sword damaged - ENEMY");
					GD.Print("damaging - ENEMY " + amount);
					_currentHealth -= amount;
					break;
				case PlayerCharacter.DamageType.ARROW:
					GD.Print("arrow damaged - ENEMY");
					GD.Print("damaging - ENEMY" + amount);
					_currentHealth -= amount;
					break;
				case PlayerCharacter.DamageType.MAGIC:
					GD.Print("magic damaged - ENEMY");
					GD.Print("damaging - ENEMY" + amount);
					_currentHealth -= amount;
					break;
				default:
					GD.Print("ERROR - ENEMY");
					break;
			}
		}
	}
	
	// Marks the enemy dead and removes it from the scene.
	public void killEnemy()
	{
		_alive = false;
		_currentHealth = 0;
		GD.Print($"killed {Name} - ENEMY");
		QueueFree();
	}
	
	//INTERACTIONS

	// Checks the hitbox for the player (damage not applied yet; placeholder).
	public void attack( AttackType type)
	{
		int multiplier;
		PlayerCharacter.DamageType damageType = PlayerCharacter.DamageType.SWORD; 
		foreach( Node2D body in hitbox.GetOverlappingBodies() )
		{
			if (body != this && (body is PlayerCharacter e))
			{
				switch (type)
				{
					case AttackType.ARROW:
						multiplier = 4;
						damageType = PlayerCharacter.DamageType.ARROW;
						break;
					case AttackType.MAGIC:
						multiplier = 2;
						damageType = PlayerCharacter.DamageType.MAGIC;
						break;
					case AttackType.SWORD:
						multiplier = 1;
						damageType = PlayerCharacter.DamageType.SWORD;
						break;
					default:
						multiplier = 1;
						break;
				}
				e.takeDamage(_baseDamage * multiplier, damageType);
			}
		}
	}

	// Returns the normalized direction toward the target and updates facing.
	public Vector2 followTarget(double delta, Node2D target)
	{
		var dir = (target.GlobalPosition - GlobalPosition).Normalized();
		//GD.Print(dir + "FOLLOWING - ENEMY");
		updateFacing(dir);
		return dir;
	}
	
	// Ends the attack state; meant to be called when the attack animation finishes.
	public void attackDone()
	{
		_targetPosition = new Vector2();
		_attacking = false;
	}
	
	// HITBOX
	
	// Repositions the hitbox to the side the enemy is facing.
	public void updateHitboxOffset()
	{
		var x = _hitboxOffset.X;
		var y = _hitboxOffset.Y;

		switch (_currentDirection)
		{
			case PlayerCharacter.FacingDirection.LEFT:
				hitbox.Position = new Vector2(-x, y);
				break;
			case PlayerCharacter.FacingDirection.RIGHT:
				hitbox.Position = new Vector2(x, y);
				break;
			case PlayerCharacter.FacingDirection.UP:
				hitbox.Position = new Vector2(y, -x);
				break;
			case PlayerCharacter.FacingDirection.DOWN:
				hitbox.Position = new Vector2(-y, x);
				break;
		}
	}
}