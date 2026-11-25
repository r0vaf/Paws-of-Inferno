using System;
using Godot;
namespace PawsofInferno.scripts.UI.Toutorial;

public partial class WASDToutorialPrompt : ToutorialPrompt
{
    bool _criteriaMet = false;
    public override void _Process(double delta)
    {
        if (Active && PlayerCharacter.Instance != null && PlayerCharacter.Instance.Velocity.Length() >= PlayerCharacter.Instance.BaseMovementSpeed && !_criteriaMet)
        {
            timer.Start(3f);
            _criteriaMet = true;
        }
    }

    public override bool CriteriaMet()
    {
        return timer.TimeLeft <= 0 && _criteriaMet;
    }

}