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
	private readonly List<(PackedScene Scene, string Name)> _weaponPool = new();
	
	// Player Leveling Attributes
	public int _currentLevel { get; private set; } = 0; // Current level of the player
	public int  MaxLevel { get; private set; } = 1000; //
	public float _currentXP { get; private set; } = 0f; // Current XP the player has
	public float _currentMaxXP { get; private set; } = 100f; // Default XP needed for leveling up
	private int _pendingWeaponUpgrades;
	public int PendingWeaponUpgrades => _pendingWeaponUpgrades;
	public float XPMULTIPLIER { get; private set; } = 1.5f; // Multiplier for XP needed for next level
	//
	// // Health
	// public int _currentHealth { get; private set; }

	// Adds Running Speed to the Stats group in the Godot editor, 
	// allowing it to be set in the inspector.
	[ExportGroup ("Stats")]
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

		AddChild(damageTimer);
		// static instance of the player character initialization for easy access from other scripts. - AL
		Instance = this;
		InitializeWeaponPool();
		
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!Alive)
		{ return; }

		// If not taking damage, play walk animations based on velocity.
		if (damageTimer.TimeLeft <= 0)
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
	// public bool isAlive(int subtractHealth = 0)
	// { if (_currentHealth - subtractHealth > 0) { return true; } else { return false; } }

	// Restores health, capped at MAX_HEALTH.
	public void heal(int amount)
	{
		// If the player is not alive, do not heal.
		if (!Alive) {return;}
		
		// If the player is already at max health, do not heal.
		if (_currentHealth + amount >= _currentMaxHealth)
		{
			_currentHealth = _currentMaxHealth;
			GD.Print("Max Health Reached - PLAYER");
		}
		else
		{
			GD.Print("healing - PLAYER " + amount);
			_currentHealth += amount;
			GD.Print("PLAYER | Emitting Signal - Health Changed");
			EmitSignal(SignalName.HealthChanged, _currentHealth);
		}
		
	}

	public override bool TakeDamage(int damage, AttackType damageType, CharacterTemplate attacker = null)
	{
		if (!Alive || damageTimer.TimeLeft > 0) return false;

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
		damageTimer.Start(0.5f);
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

	public void GainXP(float amount)
	{
		_currentXP += amount;
		LevelUp();
		EmitSignal(SignalName.XPChanged, _currentXP);
	}

	public void LevelUp()
	{
		while (_currentLevel < MaxLevel && _currentXP >= _currentMaxXP)
		{
			_currentXP -= _currentMaxXP;
			_currentLevel++;
			_currentMaxXP *= XPMULTIPLIER;

			if (MyWeapons.Any(weapon => IsInstanceValid(weapon) && weapon.CanLevelUp) ||
				(MyWeapons.Any(weapon => !IsInstanceValid(weapon)) &&
					_weaponPool.Any(offer => !IsWeaponEquipped(offer.Scene))))
				_pendingWeaponUpgrades++;

			EmitSignal(SignalName.LevelChanged, _currentLevel);
		}
	}

	public bool TryUpgradeWeapon(int slot)
	{
		if (!Alive || _pendingWeaponUpgrades == 0 || slot < 0 || slot >= MyWeapons.Length)
			return false;

		WeaponTemplate weapon = MyWeapons[slot];
		if (!IsInstanceValid(weapon) || !weapon.CanLevelUp || !weapon.LevelUp())
			return false;

		_pendingWeaponUpgrades--;
		return true;
	}

	public bool NeedsStartingWeapon { get; private set; }

	private void InitializeWeaponPool()
	{
		foreach (PackedScene scene in WeaponPool.Where(scene => IsInstanceValid(scene)).Distinct())
		{
			Node preview = scene.Instantiate();
			if (preview is WeaponTemplate weapon)
				_weaponPool.Add((scene, weapon.WeaponName));
			else
				GD.PushError($"Weapon pool scene {scene.ResourcePath} must have a WeaponTemplate root.");
			preview.Free();
		}

		NeedsStartingWeapon = _weaponPool.Count > 0 &&
			MyWeapons.Length > 0 && !MyWeapons.Any(IsInstanceValid);
	}

	private bool IsWeaponEquipped(PackedScene scene)
	{
		return MyWeapons.Any(weapon =>
			IsInstanceValid(weapon) && weapon.SceneFilePath == scene.ResourcePath);
	}

	public (PackedScene Scene, string Name)[] RollWeaponUnlocks()
	{
		int emptySlots = MyWeapons.Count(weapon => !IsInstanceValid(weapon));
		var choices = _weaponPool.Where(offer => !IsWeaponEquipped(offer.Scene)).ToArray();
		Random.Shared.Shuffle(choices.AsSpan());
		return choices.Take(emptySlots).ToArray();
	}

	public bool TryUnlockWeapon(PackedScene scene)
	{
		if (!Alive || (!NeedsStartingWeapon && _pendingWeaponUpgrades == 0) ||
			!_weaponPool.Any(offer => offer.Scene == scene) || IsWeaponEquipped(scene))
			return false;

		int slot = Array.FindIndex(MyWeapons, weapon => !IsInstanceValid(weapon));
		if (slot < 0)
			return false;

		var weapon = scene.Instantiate<WeaponTemplate>();
		weapon.Wielder = this;
		MyWeapons[slot] = weapon;
		AddChild(weapon);

		if (NeedsStartingWeapon)
			NeedsStartingWeapon = false;
		else
			_pendingWeaponUpgrades--;

		return true;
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

	private Timer damageTimer = new() {OneShot = true};
}
