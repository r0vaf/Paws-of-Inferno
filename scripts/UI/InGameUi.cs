using Godot;
using System;
using PawsofInferno.scripts;

public partial class InGameUi : Control
{
	[Export] public Button PauseButton;
	[Export] public PauseMenu pauseMenu;
	[Export] public ProgressBar xpBar;
	[Export] public ProgressBar healthBar;
	[Export] public Label PlayerLevelLabel;
	
	private PlayerCharacter playerCharacter;

	public override void _Ready()
	{
		pauseMenu.ParentUI = this;
		PauseButton.Pressed += pauseGame;
		// Wait for the player to finish _Ready() before reading its stats.
		Callable.From(InitializePlayerHud).CallDeferred();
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
		onLevelChanged(playerCharacter._currentLevel);
		onXPChanged(playerCharacter._currentXP);

		playerCharacter.HealthChanged += onHealthChanged;
		playerCharacter.XPChanged += onXPChanged;
		playerCharacter.LevelChanged += onLevelChanged;
	}

	public void pauseGame()
	{
		pauseMenu.pauseGame();
	}

	public void onHealthChanged(int current)
	{
		healthBar.MaxValue = playerCharacter._currentMaxHealth;
		healthBar.Value = current;
	}

	public void onXPChanged(float current)
	{
		xpBar.MaxValue = playerCharacter._currentMaxXP;
		xpBar.Value = current;
	}

	public void onLevelChanged(int current)
	{
		PlayerLevelLabel.Text = "" + current;
	}
}
