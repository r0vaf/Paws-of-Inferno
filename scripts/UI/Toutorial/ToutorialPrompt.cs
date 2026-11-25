using System;
using Godot;
namespace PawsofInferno.scripts.UI.Toutorial;

public partial class ToutorialPrompt : Node
{
    protected Timer timer = new Timer() { OneShot = true, WaitTime = 2f };
    [Export] public string Text;

    public bool Active { get; protected set; } = false; 
    public virtual void Activate()
    {
        Active = true;
    }

    public override void _Ready()
    {
        AddChild(timer);
    }

    public virtual bool CriteriaMet()
    {
        return timer.TimeLeft <= 0;
    }
}