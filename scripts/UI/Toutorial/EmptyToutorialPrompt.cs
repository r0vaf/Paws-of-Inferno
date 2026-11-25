using System;
using Godot;
namespace PawsofInferno.scripts.UI.Toutorial;

public partial class EmptyToutorialPrompt : ToutorialPrompt
{
    [Export] public int TimerTime;

    public override void Activate()
    {
        if(!Active)
        {
            timer.Start(TimerTime);
            Active = true;
        }
    }

    public override bool CriteriaMet()
    {
        return timer.TimeLeft <= 0;
    }
}
