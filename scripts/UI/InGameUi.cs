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
        playerCharacter = PlayerCharacter.Instance;
        //Initialize the health - Anna
        onHealthChanged(playerCharacter.BaseHealth);
        onLevelChanged(playerCharacter._currentLevel);

        PauseButton.Pressed += pauseGame;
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
        xpBar.Value = current;
    }

    public void onLevelChanged(int current)
    {
        PlayerLevelLabel.Text = "Level: " + current;
    }
}
