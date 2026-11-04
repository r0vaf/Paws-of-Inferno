using Godot;
using System;
using PawsofInferno.scripts;

public partial class InGameUi : Control
{
    [Export] public Button PauseButton;
    [Export] public PauseMenu pauseMenu;
    [Export] public ProgressBar xpBar;
    [Export] public Label healthLabel;
    
    private PlayerCharacter playerCharacter;

    public override void _Ready()
    {
        playerCharacter = GetTree().GetFirstNodeInGroup("Player") as PlayerCharacter;
        //Initialize the health - Anna
        onHealthChanged(playerCharacter.BaseHealth);

        PauseButton.Pressed += pauseGame;
        playerCharacter.HealthChanged += onHealthChanged;
        playerCharacter.XPChanged += onXPChanged;
    }

    public void pauseGame()
    {
        GetTree().Paused = true;
        pauseMenu.Visible = true;
    }

    public void onHealthChanged(int current)
    {
        GD.Print("UI | Receiving Signal - Health Changed");
        healthLabel.Text = "Health: " + current;
    }

    public void onXPChanged(int current)
    {
        xpBar.Value = current;
    }
}
