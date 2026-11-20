namespace PawsofInferno.scripts;

public partial class MeleeEnemy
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
    
    public virtual string getRunAnimation(FacingDirection dir)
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
    
    public virtual string getHurtAnimation(FacingDirection dir)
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
    
    public virtual string getDyingAnimation(FacingDirection dir)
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

    public virtual string getAttackAnimation(FacingDirection direction)
    {
        return direction switch
        {
            FacingDirection.UP => "attack_back",
            FacingDirection.DOWN => "attack_front",
            FacingDirection.RIGHT => "attack_right",
            FacingDirection.LEFT => "attack_left",
            _ => "attack_front"
        };
    }

}
