using System;
using Godot;

public partial class ImportButton : Button
{
    private FileDialog importDialog;

    public override void _Ready()
    {
        if (OS.GetName() == "Android")
        {
            Visible = false;
            Disabled = true;
        }

        importDialog = GetNode<FileDialog>("ImportDialog");
    }

    public override void _Pressed()
    {
        importDialog.Show();
    }
}
