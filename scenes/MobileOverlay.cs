using System;
using Godot;

public partial class MobileOverlay : Panel
{
    [Export]
    public Runner runner;
    public Attempt attempt;

    private Button skip;

    public override void _Ready()
    {
        if (OS.GetName() == "Android")
        {
            Visible = true;
        }

        runner.SkipAvailable += ShowSkip;
        skip = GetNode<Button>("Skip");
    }

    public void ShowSkip(Attempt attempt)
    {
        skip.Visible = !attempt.IsReplay && attempt.CanSkip;
    }
}
