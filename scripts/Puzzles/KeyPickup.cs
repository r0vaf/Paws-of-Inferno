namespace PawsofInferno.scripts;

using Godot;

public partial class KeyPickup : ItemDropTemplate
{
	public override void _Ready()
	{
		Sprite.AnimationFinished += OnAnimationFinished;
		BodyEntered += OnBodyEntered;
		Sprite.Play("idle");
	}

	protected override void OnBodyEntered(Node2D body)
	{
		// Only a living player can collect the key, and it can only happen once.
		if (_collected || body is not PlayerCharacter player || !player.Alive)
			return;

		_collected = true;
		CollectSFX?.Play();
		Sprite.Play("collected");
		EmitSignal(SignalName.Collected);
	}
}
