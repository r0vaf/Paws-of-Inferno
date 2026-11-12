namespace PawsofInferno.scripts;

using Godot;
using System;
using System.Collections.Generic;

public partial class MeleeEnemy : EnemyTemplate
{
	
	Timer attackTimer = new Timer() {OneShot = true};

	[Export] AnimatedSprite2D animatedSprite2D;
	[Export] Area2D sight;

	private PlayerCharacter playerCharacter;
	
	// Don't need Level
	// _Strength is on parent class

	[ExportGroup ("Stats")]
	[Export] protected int reloadTime;
	[Export] protected double attackRange;

	private bool _attacking;

	// Movement
	private State _currentState;
	private FacingDirection _currentFacingDirection;
	private Vector2 _targetPosition;

	public override void _Ready()
	{
		_currentState = State.ROAMING;
		_currentMaxHealth = BaseHealth;
		_currentHealth = _currentMaxHealth; 
		_currentStrength = BaseStrength;
		_currentMovementSpeed = BaseMovementSpeed;
		MyTeam = Team.ENEMIES;

		AddChild(attackTimer);
		attackTimer.Timeout += attackDone;

		playerCharacter = GetTree().GetFirstNodeInGroup("Player") as PlayerCharacter;
	}

	// UPDATES EVERY FRAME
	// Chase the player. Changed from when visible to always, will just despawn if too far away.
	public override void _Process(double delta)
	{
		if (!Alive) return;

		Vector2 direction = new Vector2();
		if (playerCharacter != null)
		{
			direction = followTarget(delta, playerCharacter);
			if (!_attacking && GlobalPosition.DistanceTo(playerCharacter.GlobalPosition) <= attackRange)
			{
				_attacking = true;
				animatedSprite2D.Play(getRunAnimation(_currentFacingDirection));
				GD.Print("ENEMY | Attacking player");
			} 


			// Will need to write logic to despawn the enemy if it gets too far away from the player.

		}

		processMovement(delta, direction);

	}

	// MOVEMENT
	// Applies movement for the frame: runs attack check, syncs hitbox, sets velocity, animates, moves.
	public void processMovement(double delta, Vector2 direction)
	{
		if (_attacking)
		{
			attack();
		}

		var velocity = direction * _currentMovementSpeed;
		Velocity = velocity;
		playWalkAnimation(direction);


		MoveAndSlide();

	}

	// ANIMATION
	// Updates facing from the movement direction and plays the matching run animation.
	public void playWalkAnimation(Vector2 direction)
	{
		updateFacingDirection(direction);
		animatedSprite2D.Play(getRunAnimation(_currentFacingDirection));
	}

	// Picks facing from the dominant axis. +Y is DOWN in Godot 2D.
	public void updateFacingDirection(Vector2 direction)
	{
		if (direction == Vector2.Zero) return;

		if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
		{
			_currentFacingDirection = direction.X > 0 ? FacingDirection.RIGHT : FacingDirection.LEFT;
		}
		else
		{
			_currentFacingDirection = direction.Y > 0 ? FacingDirection.DOWN : FacingDirection.UP;
		}
	}


	// I REPLACED SIGHT WITH THE FACT THAT THE ENEMY ALWAYS KNOW WHERE THE PLAYER IS.

	// THE ENEMY DOES NOT NEED TO HEAL.

	public override bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null)
	{
		if (!Alive) return false;

		if (_currentHealth - damage <= 0)
		{ killEnemy(attacker); }
		else
		{
			if (enemyWeakness == AttackType.NONE)
			{ // No weakness
				GD.Print("ENEMY | Has no weakness");
				GD.Print("ENEMY | Taking damage: " + damage);
				_currentHealth -= damage;
			} 
			else
			{
				if (damageType == enemyWeakness)
				{
					GD.Print("ENEMY | Weak to attack type: " + damageType);
					GD.Print("ENEMY | Taking damage: " + damage);
					_currentHealth -= (int)(damage * 1.2);
				}
				else if (damageType == enemyResistance)
				{
					GD.Print("ENEMY | Resistant to attack type: " + damageType);
					GD.Print("ENEMY | Taking damage: " + damage);
					_currentHealth -= (int)(damage * 0.8);
				}
				else
				{
					GD.Print("ENEMY | Default case for attack type: " + damageType);
					GD.Print("ENEMY | Taking damage: " + damage);
					_currentHealth -= damage;
				}
			}
		}
		// Play hurt animation
		animatedSprite2D.Play(getHurtAnimation(_currentFacingDirection));
		animatedSprite2D.SetFrame(0);
		return true;
	}

	public override void killEnemy(CharacterTemplate attacker = null)
	{
		Alive = false;
		_currentHealth = 0;
		GD.Print("ENEMY | Killed by: " + (attacker != null ? attacker.EntityName : "Unknown"));
		onDied?.Invoke();

		// Sending an event to the player that an enemy has been killed.
		// This will be used for puzzles and exp tracking. - Matthew Houle [0461754]
		attacker?.RegisterKill(this);

		// calls function in PlayerCharacter to gain XP when an enemy is killed. - AL
		PlayerCharacter.Instance.GainXP(XPValue);

		QueueFree();
	}

    // INTERACTIONS
    public override void attack()
	{
		if (!IsInstanceValid(playerCharacter) || !playerCharacter.Alive)
		return;

		// Stop attacking when the player leaves melee range.
		if (GlobalPosition.DistanceTo(playerCharacter.GlobalPosition) > attackRange)
		{
			_attacking = false;
			return;
		}

		// Wait until the previous attack's cooldown finishes.
		if (!attackTimer.IsStopped())
			return;

		// Write new attack logic here.
		playerCharacter.TakeDamage(_currentStrength, AttackType.MELEE, this);
		attackTimer.Start(Mathf.Max(0.1, reloadTime));
	}

	public override Vector2 followTarget(double delta, Node2D target)
	{
		var dir = (target.GlobalPosition - GlobalPosition).Normalized();

		updateFacingDirection(dir);
		return dir;
	}

	public override void attackDone()
	{
		_targetPosition = new Vector2();
		_attacking = false;
		//myWeapon.attackFinished();
	}


	public override void RegisterKill(CharacterTemplate other)
	{
		return; // Melee enemies do not track kills. Abstract method implementation.
	}

}
