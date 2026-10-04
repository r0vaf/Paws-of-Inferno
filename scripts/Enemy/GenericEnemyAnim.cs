namespace PawsofInferno.scripts;

public partial class GenericEnemy
{
    // UP/DOWN swapped in the commented-out versions too (UP = "back", DOWN = "front"), so they're correct when re-enabled.

    // public virtual string getIdleAnimation(PlayerCharacter.FacingDirection dir)
    // {
    //     switch(dir)
    //     {
    //         case PlayerCharacter.FacingDirection.UP:
    //             return "idle_back";
    //         case PlayerCharacter.FacingDirection.DOWN:
    //             return "idle_front";
    //         case PlayerCharacter.FacingDirection.RIGHT:
    //             return "idle_right";
    //         case PlayerCharacter.FacingDirection.LEFT:
    //             return "idle_left";
    //         default:
    //             return "idle_front";
    //     }
    // }
    // public virtual string getWalkAnimation(PlayerCharacter.FacingDirection dir)
    // {
    //     switch(dir)
    //     {
    //         case PlayerCharacter.FacingDirection.UP:
    //             return "walk_back";
    //         case PlayerCharacter.FacingDirection.DOWN:
    //             return "walk_front";
    //         case PlayerCharacter.FacingDirection.RIGHT:
    //             return "walk_right";
    //         case PlayerCharacter.FacingDirection.LEFT:
    //             return "walk_left";
    //         default:
    //             return "walk_front";
    //     }
    // }
    
    public virtual string getRunAnimation(PlayerCharacter.FacingDirection dir)
    {
        return "run";
        // switch(dir)
        // {
        //     case PlayerCharacter.FacingDirection.UP:
        //         return "run_back";
        //     case PlayerCharacter.FacingDirection.DOWN:
        //         return "run_front";
        //     case PlayerCharacter.FacingDirection.RIGHT:
        //         return "run_right";
        //     case PlayerCharacter.FacingDirection.LEFT:
        //         return "run_left";
        //     default:
        //         return "run_front";
        // }
    }
    
    // public virtual string getHurtAnimation(PlayerCharacter.FacingDirection dir)
    // {
    //     switch(dir)
    //     {
    //         case PlayerCharacter.FacingDirection.UP:
    //             return "hurt_back";
    //         case PlayerCharacter.FacingDirection.DOWN:
    //             return "hurt_front";
    //         case PlayerCharacter.FacingDirection.RIGHT:
    //             return "hurt_right";
    //         case PlayerCharacter.FacingDirection.LEFT:
    //             return "hurt_left";
    //         default:
    //             return "hurt_front";
    //     }
    // }
    
    public virtual string getDyingAnimation(PlayerCharacter.FacingDirection dir)
    {
        return "death";
        // switch(dir)
        // {
        //     case PlayerCharacter.FacingDirection.UP:
        //         return "dying_back";
        //     case PlayerCharacter.FacingDirection.DOWN:
        //         return "dying_front";
        //     case PlayerCharacter.FacingDirection.RIGHT:
        //         return "dying_right";
        //     case PlayerCharacter.FacingDirection.LEFT:
        //         return "dying_left";
        //     default:
        //         return "dying_front";
        // }
    }
    
    // public virtual string getAttackAnimation(PlayerCharacter.FacingDirection dir)
    // {
    //     switch(dir)
    //     {
    //         case PlayerCharacter.FacingDirection.UP:
    //             return "attack_back";
    //         case PlayerCharacter.FacingDirection.DOWN:
    //             return "attack_front";
    //         case PlayerCharacter.FacingDirection.RIGHT:
    //             return "attack_right";
    //         case PlayerCharacter.FacingDirection.LEFT:
    //             return "attack_left";
    //         default:
    //             return "attack_front";
    //     }
    // }
}