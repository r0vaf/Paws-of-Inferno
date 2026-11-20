namespace PawsofInferno.scripts;

using Godot;

public partial class RangedEnemy
{
    private static string GetDirectionSuffix(FacingDirection direction)
    {
        return direction switch
        {
            FacingDirection.UP => "back",
            FacingDirection.DOWN => "front",
            FacingDirection.LEFT => "left",
            FacingDirection.RIGHT => "right",
            _ => "front"
        };
    }

    public virtual string getRunAnimation(FacingDirection direction)
        => $"run_{GetDirectionSuffix(direction)}";

    public virtual string getHurtAnimation(FacingDirection direction)
        => $"hurt_{GetDirectionSuffix(direction)}";

    public virtual string getDyingAnimation(FacingDirection direction)
        => $"dying_{GetDirectionSuffix(direction)}";

    private void UpdateFacingDirection(Vector2 direction)
    {
        if (direction == Vector2.Zero)
            return;

        if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
            _currentFacingDirection = direction.X > 0 ? FacingDirection.RIGHT : FacingDirection.LEFT;
        else
            _currentFacingDirection = direction.Y > 0 ? FacingDirection.DOWN : FacingDirection.UP;
    }

    private void PlayMovementAnimation(Vector2 direction)
    {
        string current = animatedSprite2D.Animation.ToString();

        // Let attack and hurt animations finish before switching back to movement.
        if (animatedSprite2D.IsPlaying() &&
            (current.StartsWith("attack_") || current.StartsWith("hurt_")))
        {
            return;
        }

        string runAnimation = getRunAnimation(_currentFacingDirection);

        if (direction != Vector2.Zero)
        {
            animatedSprite2D.Play(runAnimation);
        }
        else if (animatedSprite2D.IsPlaying() || animatedSprite2D.Animation != runAnimation)
        {
            // Use the first run frame as a standing pose.
            animatedSprite2D.Stop();
            animatedSprite2D.Animation = runAnimation;
            animatedSprite2D.SetFrame(0);
        }
    }

    private void PlayAttackAnimation()
    {
        animatedSprite2D.Stop();
        animatedSprite2D.Play($"attack_{GetDirectionSuffix(_currentFacingDirection)}");
    }
}