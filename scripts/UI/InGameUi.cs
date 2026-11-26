using Godot;
using System;
using PawsofInferno.scripts;

public partial class InGameUi : Control
{
	[Export] public Button PauseButton;
	[Export] public PauseMenu pauseMenu;
	[Export] public ProgressBar xpBar;
	[Export] public Label healthLabel;
	[Export] public Label PlayerLevelLabel;
	
	private PlayerCharacter playerCharacter;

	public override void _Ready()
	{
		PauseButton.Pressed += pauseGame;
		// Wait for the player to finish _Ready() before reading its stats.
		Callable.From(InitializePlayerHud).CallDeferred();
	}

    public override void _Process(double delta)
    {
        base._Process(delta);
		if(Input.IsActionJustPressed("pause"))
		{
			pauseGame();
		}
    }

	private void InitializePlayerHud()
	{
		playerCharacter = PlayerCharacter.Instance;
		if (!IsInstanceValid(playerCharacter))
		{
			GD.PushError($"{GetPath()}: PlayerCharacter.Instance is missing.");
			return;
		}

		onHealthChanged(playerCharacter.BaseHealth);
		CreateWeaponUpgradeControls();
		onLevelChanged(playerCharacter._currentLevel);
		onXPChanged(playerCharacter._currentXP);

		playerCharacter.HealthChanged += onHealthChanged;
		playerCharacter.XPChanged += onXPChanged;
		playerCharacter.LevelChanged += onLevelChanged;
	}

	public void pauseGame()
	{
		GetTree().Paused = true;
		pauseMenu.Visible = true;
	}

	public void onHealthChanged(int current)
	{
		healthLabel.Text = "Health: " + current;
	}

	public void onXPChanged(float current)
	{
		xpBar.MaxValue = playerCharacter._currentMaxXP;
		xpBar.Value = current;
	}

	public void onLevelChanged(int current)
	{
		PlayerLevelLabel.Text = "Level: " + current;
		UpdateWeaponUpgradeButtons();
	}
}
