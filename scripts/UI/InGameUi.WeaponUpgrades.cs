using Godot;

public partial class InGameUi
{
	private ColorRect _weaponUpgradeOverlay;
	private Label _weaponUpgradeTitle;
	private Button[] _weaponUpgradeButtons;
	private PackedScene[] _weaponUnlocksByButton;
	private (PackedScene Scene, string Name)[] _offeredUnlocks;
	private bool _pausedForWeaponUpgrade;

	private void CreateWeaponUpgradeControls()
	{
		_weaponUpgradeOverlay = new ColorRect
		{
			Name = "WeaponUpgradeOverlay",
			Color = new Color(0f, 0f, 0f, 0.6f),
			MouseFilter = MouseFilterEnum.Stop,
			Visible = false
		};
		AddChild(_weaponUpgradeOverlay);
		_weaponUpgradeOverlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		var center = new CenterContainer { MouseFilter = MouseFilterEnum.Ignore };
		_weaponUpgradeOverlay.AddChild(center);
		center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		var panel = new PanelContainer();
		center.AddChild(panel);

		var rows = new VBoxContainer();
		panel.AddChild(rows);
		_weaponUpgradeTitle = new Label { HorizontalAlignment = HorizontalAlignment.Center };
		rows.AddChild(_weaponUpgradeTitle);

		_weaponUpgradeButtons = new Button[playerCharacter.MyWeapons.Length];
		_weaponUnlocksByButton = new PackedScene[_weaponUpgradeButtons.Length];
		for (int index = 0; index < _weaponUpgradeButtons.Length; index++)
		{
			int slot = index;
			var button = new Button();
			button.Pressed += () =>
			{
				PackedScene scene = _weaponUnlocksByButton[slot];
				bool chosen = scene != null
					? playerCharacter.TryUnlockWeapon(scene)
					: playerCharacter.TryUpgradeWeapon(slot);

				if (chosen)
					_offeredUnlocks = null;

				RefreshWeaponUpgradeControls();
			};

			_weaponUpgradeButtons[slot] = button;
			rows.AddChild(button);
		}

		pauseMenu.VisibilityChanged += UpdateWeaponUpgradeButtons;
	}

	private void UpdateWeaponUpgradeButtons()
	{
		// XP can be awarded in physics processing. Let that frame finish before pausing.
		Callable.From(RefreshWeaponUpgradeControls).CallDeferred();
	}

	private void RefreshWeaponUpgradeControls()
	{
		if (!IsInstanceValid(playerCharacter) || !playerCharacter.Alive)
		{
			_weaponUpgradeOverlay.Hide();
			return;
		}

		SceneTree tree = GetTree();
		if (tree.Paused && !_pausedForWeaponUpgrade)
			return;

		bool starting = playerCharacter.NeedsStartingWeapon;
		int pending = playerCharacter.PendingWeaponUpgrades;
		bool canChoose = starting || pending > 0;
		_weaponUpgradeTitle.Text = starting
			? "Choose your starting weapon"
			: $"Choose a weapon to unlock or upgrade ({pending} available)";

		if (canChoose && _offeredUnlocks == null)
			_offeredUnlocks = playerCharacter.RollWeaponUnlocks();

		int unlockIndex = 0;
		Button firstChoice = null;
		for (int slot = 0; slot < _weaponUpgradeButtons.Length; slot++)
		{
			Button button = _weaponUpgradeButtons[slot];
			WeaponTemplate weapon = playerCharacter.MyWeapons[slot];
			_weaponUnlocksByButton[slot] = null;
			button.Hide();

			if (!canChoose)
				continue;

			if (IsInstanceValid(weapon))
			{
				if (starting || !weapon.CanLevelUp)
					continue;

				button.Text = $"{weapon.WeaponName}  Lv. {weapon.Level} → {weapon.Level + 1}";
			}
			else
			{
				if (unlockIndex >= _offeredUnlocks.Length)
					continue;

				var offer = _offeredUnlocks[unlockIndex++];
				_weaponUnlocksByButton[slot] = offer.Scene;
				button.Text = $"Unlock {offer.Name}";
			}

			button.Show();
			firstChoice ??= button;
		}

		if (firstChoice == null)
		{
			if (_pausedForWeaponUpgrade)
			{
				_weaponUpgradeOverlay.Hide();
				PauseButton.Disabled = false;
				_pausedForWeaponUpgrade = false;
				tree.Paused = false;
			}

			return;
		}

		if (!_pausedForWeaponUpgrade)
		{
			_pausedForWeaponUpgrade = true;
			tree.Paused = true;
			PauseButton.Disabled = true;
			_weaponUpgradeOverlay.Show();
			firstChoice.GrabFocus();
		}
		else if (GetViewport().GuiGetFocusOwner() == null)
		{
			firstChoice.GrabFocus();
		}
	}
}
