namespace PawsofInferno.scripts;

using Godot;

public partial class WeaponOrbit : Node2D
{
	[Export] private float _degreesPerSecond = 30f;
	[Export] private PlayerCharacter _player;
	[Export] private AnimatedSprite2D _playerSprite;
	[Export] private Marker2D[] _slotMarkers = new Marker2D[3];

	public override void _Process(double delta)
	{
		RotationDegrees += _degreesPerSecond * (float)delta;

		WeaponTemplate[] weapons = _player.MyWeapons;
		int slotCount = System.Math.Min(weapons.Length, _slotMarkers.Length);

		for (int slot = 0; slot < slotCount; slot++)
		{
			WeaponTemplate weapon = weapons[slot];
			Marker2D marker = _slotMarkers[slot];

			if (!IsInstanceValid(weapon) || !IsInstanceValid(marker))
				continue;

			PlaceIcon(weapon.PrimaryIcon, marker.GlobalPosition);

			if (IsInstanceValid(weapon.SecondaryIcon))
			{
				weapon.SecondaryIcon.Visible = weapon.Level >= 5;

				if (weapon.SecondaryIcon.Visible)
					PlaceIcon(weapon.SecondaryIcon, ToGlobal(-marker.Position));
			}
		}
	}

	private void PlaceIcon(Sprite2D icon, Vector2 position)
	{
		if (!IsInstanceValid(icon))
			return;

		icon.GlobalPosition = position;

		bool isBehindPlayer = position.Y < GlobalPosition.Y;
		icon.ZIndex = _playerSprite.ZIndex + (isBehindPlayer ? -1 : 1);
	}
}
