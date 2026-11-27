using System;
using Godot;

namespace PawsofInferno.scripts.UI.Toutorial;

public partial class ToutorialPrompter : CanvasLayer
{
    [Export] private ToutorialPrompt[] _prompts;
    [Export] private Label _promptLabel;
    [Export] private Control container;

    public string CurrentPromptText { get;
        private set
        {
            if(field != value)
            {
                field = value;
                AnimatePromt(value);
            }
        }
    }

    private SceneTree _tree;

    public override void _Ready()
    {
        _tree = GetTree();
    }

    int currentPromptIndex = 0;
    public override void _Process(double delta)
    {
        if (_prompts.Length > currentPromptIndex && !_tree.Paused)
        {
            if (_prompts[currentPromptIndex].CriteriaMet())
{
                currentPromptIndex++;

                // Was getting an index out of bounds error here.
                // Just adding this so there's no pointless errors showing up in the console. -M
                if (currentPromptIndex >= _prompts.Length)
                {
                    container.Hide();
                    return;
                }
            }
            CurrentPromptText = _prompts[currentPromptIndex].Text;
            _prompts[currentPromptIndex].Activate();
        }
        else
        {
            container.Hide();
        }
    }

    public void AnimatePromt(string text)
    {
        _promptLabel.Text = text;
        if(text == "" || text == null)
        {
            container.Hide();
            return;
        }
        container.Show();
        _promptLabel.Modulate = new Color(1, 1, 1, 0);
        _promptLabel.CreateTween().TweenProperty(_promptLabel, "modulate:a", 1f, 0.5f);
    }



}
