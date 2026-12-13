using System;
using Godot;

public partial class MobileOverlay : Panel
{
    [Export]
    private Runner runner;
    private Attempt attempt;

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
