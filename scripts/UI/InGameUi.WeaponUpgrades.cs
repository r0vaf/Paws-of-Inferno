using Godot;
using PawsofInferno.scripts.UI;

public partial class InGameUi
{
	public bool PreventPause => LevelUpUnlocksScreen.Visible;

	[Export]
	public LevelUpUnlocksScreen LevelUpUnlocksScreen;
	
}
