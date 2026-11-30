namespace PawsofInferno.scripts;

using Godot;

public partial class HealthDrop : ItemDropTemplate
{
	[ExportGroup("Stats")]
	[Export] private int HealAmount = 35;

	public override void _Ready()
	{
		Sprite.AnimationFinished += OnAnimationFinished;
		BodyEntered += OnBodyEntered;
		Sprite.Play("idle");
	}

	protected override void OnBodyEntered(Node2D body)
	{
		if (_collected || body is not PlayerCharacter player || !player.Alive)
			return;

		_collected = true;
		CollectSFX?.Play();
		Sprite.Play("collected");
		player.heal(HealAmount);
	}
}
