namespace PawsofInferno.scripts;
using Godot;
using System.Collections.Generic;

public partial class GenericEnemy: LevelCharacter
{
	Timer attackTimer = new  Timer(){OneShot = true};
	
	// CREATES FIELDS IN ENGINE & PULLS NODES FROM ENGINE
	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] Area2D sight;
	[Export] Weapon myWeapon;
	
	//PRIVATE FIELDS
	// private int _currentHealth; // Moved to CustomEntity
	private int _currentLvl;
	protected int _strength;
	[Export]protected int _reloadTime;
	private bool _attacking;
	// private bool _alive; // Moved to CustomEntity
	
	private Vector2 _targetPosition;
	private FacingDirection _currentDirection;
	private List<Node2D> _attackedBodies = new List<Node2D>();
	private State _currentState;
	

	//CONSTANTS
	private const int MAX_LEVEL = 100;

	public GenericEnemy()
	{
		EntityName = "Generic Enemy";
		Description = "A generic enemy description.";

		MaxHealth = 100;
	}

	private enum State
	{
		ROAMING,
		FOLLOWING,		
		ATTACKING,
		FLEEING,
		HEALING
	}
	
	// INITIALIZES, UPDATES ONLY ONCE
	// Sets starting values
	public override void _Ready()
	{
		_currentState = State.ROAMING;
		CurrentHealth = MaxHealth;
		Alive = true;
		
		AddChild(attackTimer);
		attackTimer.Timeout += attackDone;
	}
	
	// UPDATES EVERY FRAME
	// Chases the player if visible (starting the attack state on first sight), then moves.
	public override void _PhysicsProcess(double delta)
	{
		if (!Alive) return;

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
			attack(myWeapon.MyAttackType);
		}
		
		
		var velocity = inputDirection *  MovementSpeed;
	
		Velocity = velocity; 
		playWalkAnimation(inputDirection);
		
		if (IsInstanceValid(myWeapon))
		{
			myWeapon.updateFaceDirection(_currentDirection);
		}
		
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
			_currentDirection = dir.X > 0 ? FacingDirection.RIGHT : FacingDirection.LEFT;
		}
		else
		{
			_currentDirection = dir.Y > 0 ? FacingDirection.DOWN : FacingDirection.UP;
		}
	}
	
	// SIGHT
	// Returns true (and outputs the player) if a PlayerCharacter is inside the sight area.
	public bool isPlayerVisible(out PlayerLevelCharacter c)
	{
		foreach( Node2D body in sight.GetOverlappingBodies() )
		{
			if (body != this && (body is PlayerLevelCharacter e))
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
		if (CurrentHealth + amount >= MaxHealth)
		{
			CurrentHealth = MaxHealth;
			GD.Print("Max Health Reached - ENEMY");
		}
		else
		{
			GD.Print("healing ENEMY" + amount);
			CurrentHealth += amount;
		}
		
	}

	// Subtracts health by damage type; kills the enemy if health would reach 0. Ignored if already dead.
	public override bool TakeDamage(int amount, AttackType  type)
	{
		if (!Alive) return false; 

		if (CurrentHealth - amount <= 0)
		{
			killEnemy();
		}
		else
		{
			switch (type)
			{
				case AttackType.SWORD:
					GD.Print("sword damaged - ENEMY");
					GD.Print("damaging - ENEMY " + amount);
					CurrentHealth -= amount;
					break;
				case AttackType.ARROW:
					GD.Print("arrow damaged - ENEMY");
					GD.Print("damaging - ENEMY" + amount);
					CurrentHealth -= amount;
					break;
				case AttackType.MAGIC:
					GD.Print("magic damaged - ENEMY");
					GD.Print("damaging - ENEMY" + amount);
					CurrentHealth -= amount;
					break;
				default:
					GD.Print("ERROR - ENEMY");
					break;
			}
		}
		animatedSprite2D.Play(getHurtAnimation(_currentDirection));
		animatedSprite2D.SetFrame(0);
		return true;
	}
	
	// Marks the enemy dead and removes it from the scene.
	public void killEnemy()
	{
		Alive = false;
		CurrentHealth = 0;
		GD.Print($"killed {((Node)this).Name} - ENEMY");
		onDied?.Invoke();

		// Sending an event to the player that an enemy has been killed.
		// This will be used for puzzles and exp tracking. - Matthew Houle [0461754]
		var player = GetTree().GetFirstNodeInGroup("Player") as PlayerLevelCharacter;
		player?.RegisterEnemyKill();

		QueueFree();
	}
	
	//INTERACTIONS

	// Checks the hitbox for the player (damage not applied yet; placeholder).
	public void attack( AttackType type)
	{
		if (IsInstanceValid(myWeapon) && (attackTimer.TimeLeft <= 0f || attackTimer.IsStopped()))
		{
			myWeapon.attack(_strength, this);
			attackTimer.Start(_reloadTime);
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
		myWeapon.attackFinished();
	}
}