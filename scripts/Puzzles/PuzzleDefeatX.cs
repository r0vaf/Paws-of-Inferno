namespace PawsofInferno.scripts;

using Godot;
using System;



public partial class PuzzleDefeatX : Area2D {
    
    [ExportSubgroup("PuzzleSettings")]
    [Export] private float distanceRequired;
    [Export] private int enemiesRequired;
    private int enemiesDefeated;

    private bool listening;
    

    // Grabs the player from the scene
    private PlayerLevelCharacter player;

    public override void _Ready() {

        player = GetTree().GetFirstNodeInGroup("Player") as PlayerLevelCharacter;
    
    
    
    }

    public override void _Process(double delta) {

        bool playerNearby = isPlayerNearby();

        if (playerNearby && !listening) {
            GD.Print("Player is nearby!");
            player.EnemyKilled += onEnemyKilled;
            listening = true;
        } else if (!playerNearby && listening) {
            GD.Print("Player is no longer nearby!");
            player.EnemyKilled -= onEnemyKilled;
            listening = false;
        }

    }

    private bool isPlayerNearby()
    {
        if (player == null) return false;

        // Check if the player is within the required distance from the puzzle
        Vector2 playerPosition = player.GlobalPosition;
        float distance = GlobalPosition.DistanceTo(player.GlobalPosition);
        return distance <= distanceRequired;

        // - Matthew Houle [0461754]
    }

    private void onEnemyKilled()
    {
        this.enemiesDefeated++;

        if (this.enemiesDefeated >= this.enemiesRequired) {
            GD.Print("Puzzle completed!");
            QueueFree();
        }
    }


}