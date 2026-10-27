namespace PawsofInferno.scripts;

using Godot;
using System;

public partial class PuzzleDefeatAnyEnemies : Area2D {
    
    [ExportSubgroup("PuzzleSettings")]
    [Export] private float _puzzleRadius;
    [Export] private int _enemiesRequired;
    private int _enemiesDefeated;
    
    // Grabs the player from the scene
    private PlayerLevelCharacter player;

    public override void _Ready() {

        player = GetTree().GetFirstNodeInGroup("Player") as PlayerLevelCharacter;
        player?.onKilledOtherCharacter += OnEnemyKilled;
    }

    private bool IsPlayerNearby =>
        IsInstanceValid(player) 
        && GlobalPosition.DistanceTo(player.GlobalPosition) < _puzzleRadius;
    // - Matthew Houle [0461754]

    //we may complete the objective multiple times in a single frame,
    //we only want to give any potential award once
    private bool _awardGiven;
    private void OnEnemyKilled(LevelCharacter other)
    {
        if (!IsPlayerNearby || _awardGiven) return;
        
        _enemiesDefeated++;

        if (_enemiesDefeated >= _enemiesRequired)
        {
            _awardGiven = true;
            GD.Print("Puzzle completed!");
            QueueFree();
        }
    }


}