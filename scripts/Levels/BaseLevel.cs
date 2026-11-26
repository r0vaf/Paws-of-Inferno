using Godot;
using System;
using PawsofInferno.scripts;
namespace PawsofInferno.scripts;

public abstract partial class BaseLevel : Node2D
{
	[Export] public PlayerCharacter Player;
	[Export] public GameOver EndScreen;

	[Export] public GameWin VictoryScreen;

	public override void _Ready()
	{
		Player.onDied += showEndScreen;

		if (GetNodeOrNull<Door>("Door") is Door door) // MORE TEMP FOR DOOR
			door.PlayerExited += ReturnToMenu;
	}

	public void showEndScreen()
	{
		GD.Print("Showing end screen");
		EndScreen.Visible = true;
		GetTree().Paused = true;
	}

	// THIS IS A TEMPORARY METHOD FOR RETURNING TO THE MENU AFTER THE PLAYER EXITS THE DOOR
	// NEED TO ADD A WIN CONDITION WHEN THE PLAYER COMPLETES THE LEVEL
	private void ReturnToMenu()
	{
		GetTree().CallDeferred(
			SceneTree.MethodName.ChangeSceneToFile,
			"res://scenes/start-menu.tscn");
	}

	private void showVictoryScreen()
	{
		GetTree().Paused = true;
		GD.Print("Showing Victory screen");
		VictoryScreen.Visible = true;
	}
	
}
