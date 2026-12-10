using System;
using Godot;

public partial class UserFolderButton : Button
{
    public override void _Pressed()
    {
        OS.ShellShowInFileManager(Constants.USER_FOLDER);
    }

    public override void _Ready()
    {
        if (OS.GetName() == "Android")
        {
            Text = $"User Folder Path: {Constants.USER_FOLDER}";
            Disabled = true;
        }
    }
}
