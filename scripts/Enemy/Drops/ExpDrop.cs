namespace PawsofInferno.scripts;

using Godot;

public partial class ExpDrop : ItemDropTemplate
{

    [ExportGroup("Stats")]
    [Export] private int ExpAmount = 35;

    protected override void OnBodyEntered(Node2D body)
    {
        if (_collected || body is not PlayerCharacter player || !player.Alive)
            return;

        _collected = true;
        CollectSFX?.Play();
        Sprite.Play("collected");
        player.GainXP(ExpAmount);
    }
}