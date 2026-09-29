namespace PawsofInferno.scripts;
using Godot;
using System;
using System.Collections.Generic;

public partial class GenericEnemy: CharacterBody2D
{
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] Area2D hitbox;
	[Export] Area2D sight;
	
	//PRIVATE FIELDS
	private int _currentHealth;
	private int _currentLvl;
	private float _speed;
	private float _currentDamage;
	
	private bool _attacking;
	private bool _alive;
	
	private Vector2 _targetPosition;
	private PlayerCharacter.FacingDirection _currentDirection;
	private Vector2 _hitboxOffset;
	private List<Node2D> _attackedBodies = new List<Node2D>();
	private State _currentState;
	
	//CONSTANTS
	private const int MAX_HEALTH = 100;
	private const int MAX_LEVEL = 100;
	private const float BASE_DAMAGE = 3.0f;

	private enum State
	{
		ROAMING,
		FOLLOWING,		
		ATTACKING,
		FLEEING,
		HEALING
	}
	
	
	// INITIALIZES, UPDATES ONLY ONCE
	public override void _Ready()
	{
		_speed = 100.0f;
		_currentState = State.ROAMING;
		_currentHealth = MAX_HEALTH;
		_hitboxOffset = hitbox.Position;
		_currentDamage = BASE_DAMAGE * (float)_currentLvl;
	}
	
	// UPDATES EVERY FRAME
	public override void _PhysicsProcess(double delta)
	{
		Vector2 vector = new Vector2();
		if (isPlayerVisible(out var body1) && !_attacking)
		{
			vector = followTarget(delta, body1);
			_attacking = true;
			animatedSprite2D.Play(getRunAnimation(_currentDirection));
		}else if (isPlayerVisible(out var body2))
		{
			vector = followTarget(delta,body2);
		}
		processMovement(delta, vector );
		MoveAndSlide();
	}


	//MOVEMENT
	public void processMovement(double delta, Vector2 inputDirection)
	{
		if (_attacking)
		{
			attack();
		}
		
		updateHitboxOffset();
		
	
		var velocity = inputDirection *  _speed;
	
		Velocity = velocity; 
		playWalkAnimation(inputDirection);
		// GD.Print(inputDirection);
		MoveAndSlide();
	}

	//ANIMATION
	public void playWalkAnimation(Vector2 dir)
	{
		if(dir.X > 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.RIGHT;
		}else if(dir.X < 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.LEFT;
			
		}else if(dir.Y > 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.UP;
		}else if(dir.Y < 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.DOWN;
		}
		if (dir.Length() == 0)
		{
			animatedSprite2D.Play( getRunAnimation(_currentDirection));
		}
		else
		{
			animatedSprite2D.Play(getRunAnimation(_currentDirection));
		}
	}
	
	// SIGHT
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
	
	public bool isPlayerClose()
	{
		foreach( Node2D body in sight.GetOverlappingBodies() )
		{
			if (body != this && (body is PlayerCharacter e))
			{
				
				return true; 
			}
		}
		return false;
	}
	
	

	// HEALTH

	public void heal(int amount)
	{
		if (_currentHealth + amount >= MAX_HEALTH)
		{
			_currentHealth = MAX_HEALTH;
			GD.Print("Max Health Reached - ENEMY");
		}
		else
		{
			GD.Print("healing ENEMY" + amount);
			_currentHealth += amount;
		}
		
	}

	public void takeDamage(int amount, PlayerCharacter.DamageType  type)
	{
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
	
	public void killEnemy()
	{
		GD.Print($"killed {Name} - ENEMY");
	}
	
	//INTERACTIONS

	public void attack()
	{
		foreach( Node2D body in hitbox.GetOverlappingBodies() )
		{
			if (body != this && (body is PlayerCharacter e))
			{
				//GD.Print($"ATTACK {e} - ENEMY");
			}
		}
	}

	public Vector2 followTarget(double delta, Node2D target)
	{
		var dir = (target.Position - Position).Normalized();
		//GD.Print(dir + "FOLLOWING - ENEMY");
		if(dir.X > 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.RIGHT;
		}else if(dir.X < 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.LEFT;
			
		}else if(dir.Y > 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.UP;
		}else if(dir.Y < 0)
		{
			_currentDirection = PlayerCharacter.FacingDirection.DOWN;
		}
		
		return dir;
	}
	
	public void attackDone()
	{
		_targetPosition = new Vector2();
		_attacking = false;
	}
	
	// HITBOX
	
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
				hitbox.Position = new Vector2(-y, x);
				break;
			case PlayerCharacter.FacingDirection.DOWN:
				hitbox.Position = new Vector2(y, -x);
				break;
		}
	}
}
