namespace PawsofInferno.scripts;

public partial class PlayerLevelCharacter
{
    // UP/DOWN are swapped relative to the old version: UP now plays the "back" sprites, DOWN the "front" ones.
    
    public string getIdleAnimation(FacingDirection dir)
    {
        switch(dir)
        {
            case FacingDirection.UP:
                return "idle_back";
            case FacingDirection.DOWN:
                return "idle_front";
            case FacingDirection.RIGHT:
                return "idle_right";
            case FacingDirection.LEFT:
                return "idle_left";
            default:
                return "idle_front";
        }
    }
    public string getWalkAnimation(FacingDirection dir)
    {
        switch(dir)
        {
            case FacingDirection.UP:
                return "walk_back";
            case FacingDirection.DOWN:
                return "walk_front";
            case FacingDirection.RIGHT:
                return "walk_right";
            case FacingDirection.LEFT:
                return "walk_left";
            default:
                return "walk_front";
        }
    }
    
    public string getRunAnimation(FacingDirection dir)
    {
        switch(dir)
        {
            case FacingDirection.UP:
                return "run_back";
            case FacingDirection.DOWN:
                return "run_front";
            case FacingDirection.RIGHT:
                return "run_right";
            case FacingDirection.LEFT:
                return "run_left";
            default:
                return "run_front";
        }
    }
    
    public string getHurtAnimation(FacingDirection dir)
    {
        switch(dir)
        {
            case FacingDirection.UP:
                return "hurt_back";
            case FacingDirection.DOWN:
                return "hurt_front";
            case FacingDirection.RIGHT:
                return "hurt_right";
            case FacingDirection.LEFT:
                return "hurt_left";
            default:
                return "hurt_front";
        }
    }
    
    public string getDyingAnimation(FacingDirection dir)
    {
        switch(dir)
        {
            case FacingDirection.UP:
                return "dying_back";
            case FacingDirection.DOWN:
                return "dying_front";
            case FacingDirection.RIGHT:
                return "dying_right";
            case FacingDirection.LEFT:
                return "dying_left";
            default:
                return "dying_front";
        }
    }
    
    public string getAttackAnimation(FacingDirection dir)
    {
        switch(dir)
        {
            case FacingDirection.UP:
                return "attack_back";
            case FacingDirection.DOWN:
                return "attack_front";
            case FacingDirection.RIGHT:
                return "attack_right";
            case FacingDirection.LEFT:
                return "attack_left";
            default:
                return "attack_front";
        }
    }
}