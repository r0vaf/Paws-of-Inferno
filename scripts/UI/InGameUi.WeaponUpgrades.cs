using Godot;

public partial class InGameUi
{
	private ColorRect _weaponUpgradeOverlay;
	private Label _weaponUpgradeTitle;
	private Button[] _weaponUpgradeButtons;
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
		for (int index = 0; index < _weaponUpgradeButtons.Length; index++)
		{
			int slot = index;
			var button = new Button();
			button.Pressed += () =>
			{
				playerCharacter.TryUpgradeWeapon(slot);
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

		int pending = playerCharacter.PendingWeaponUpgrades;
		_weaponUpgradeTitle.Text = $"Choose a weapon to upgrade ({pending} available)";

		Button firstChoice = null;
		for (int slot = 0; slot < _weaponUpgradeButtons.Length; slot++)
		{
			Button button = _weaponUpgradeButtons[slot];
			WeaponTemplate weapon = playerCharacter.MyWeapons[slot];
			button.Visible = pending > 0 && IsInstanceValid(weapon) && weapon.CanLevelUp;

			if (button.Visible)
			{
				button.Text = $"{weapon.WeaponName}  Lv. {weapon.Level} → {weapon.Level + 1}";
				firstChoice ??= button;
			}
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
