namespace PawsofInferno.scripts;

// public enum AttackType
// { SWORD, ARROW, MAGIC }

public enum AttackType
{ NONE, MELEE, RANGED, MAGIC, SWORD, ARROW}

public enum FacingDirection
{ UP, DOWN, LEFT, RIGHT }

public enum Team
{ PLAYER, ENEMIES }

public enum PuzzleState
{
    Waiting = 1,
    Active = 5,
    Finished = 0
}