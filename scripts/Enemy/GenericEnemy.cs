namespace PawsofInferno.scripts;
using Godot;
using System;
using System.Collections.Generic;

public partial class GenericEnemy: CharacterBody2D
{
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] Area2D hitbox;
	
	//PRIVATE FIELDS
	private int _currentHealth;
	private int _currentLvl;
	private float _speed = 300.0f;
	private float _runspeed = 600f;
	private bool _running;
	private bool _attacking;
	private PlayerCharacter.FacingDirection _currentDirection;
	private Vector2 _hitboxOffset;
	private List<Node2D> _attackedBodies = new List<Node2D>();
	
	//CONSTANTS
	private const int MAX_HEALTH = 10;
	private const int MAX_LEVEL = 100;
	
	
	// INITIALIZES, UPDATES ONLY ONCE
	public override void _Ready()
	{
		_currentHealth = MAX_HEALTH;
		_hitboxOffset = hitbox.Position;
	}
	
	// UPDATES EVERY FRAME
	public override void _PhysicsProcess(double _delta)
	{
		if (Input.IsActionJustPressed("attack") && !_attacking)
		{
			_attacking = true;
			
			animatedSprite2D.Play(getAttackAnimation(_currentDirection));
		};
		processMovement();
		MoveAndSlide();
	}


	//MOVEMENT
	public void processMovement()
	{
		if (_attacking)
		{
			Velocity = Vector2.Zero;
			attack();
			return;
		}
		Vector2 velocity = Velocity;

		Vector2 direction = new Vector2();
		updateHitboxOffset();
		_running = Input.IsActionPressed("sprint");
	
		velocity = direction * (_running ? _runspeed : _speed);
	
		Velocity = velocity; 
		playWalkAnimation(direction);
		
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
			animatedSprite2D.Play( getIdleAnimation(_currentDirection));
		}
		else
		{
			var anim = _running ? getRunAnimation(_currentDirection) : getWalkAnimation(_currentDirection);
			animatedSprite2D.Play(anim);
		}
	}

	// HEALTH

	public void heal(int amount)
	{
		if (_currentHealth + amount >= MAX_HEALTH)
		{
			_currentHealth = MAX_HEALTH;
			GD.Print("Max Health Reached");
		}
		else
		{
			GD.Print("healing " + amount);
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
					GD.Print("sword damaged");
					GD.Print("damaging " + amount);
					_currentHealth -= amount;
					break;
				case PlayerCharacter.DamageType.ARROW:
					GD.Print("arrow damaged");
					GD.Print("damaging " + amount);
					_currentHealth -= amount;
					break;
				case PlayerCharacter.DamageType.MAGIC:
					GD.Print("magic damaged");
					GD.Print("damaging " + amount);
					_currentHealth -= amount;
					break;
				default:
					GD.Print("ERROR");
					break;
			}
		}
	}
	
	public void killEnemy()
	{
		GD.Print($"killed {Name}");
	}
	
	//INTERACTIONS

	public void attack()
	{
		foreach( Node2D body in hitbox.GetOverlappingBodies())
		{
			if (body != this && !_attackedBodies.Contains(body))
			{
				GD.Print("ATTACK ATTACK");
				_attackedBodies.Add(body);
			}
		}
	}
	
	public void attackDone()
	{
		_attacking = false;
		_attackedBodies.Clear();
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
