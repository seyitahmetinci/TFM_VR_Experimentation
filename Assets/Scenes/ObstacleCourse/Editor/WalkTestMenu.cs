using UnityEditor;

/// <summary>
/// Lets foot walking be tried without trackers: hold a controller in each hand and lift them in turn.
/// It only exists in the editor, and a run made this way is marked in the runs file.
/// </summary>
public static class WalkTestMenu
{
    private const string Item = "TFM/Obstacle Course Walk test: controllers as feet";

    private static bool IsOn => EditorPrefs.GetBool(FootInput.ControllersAsFeetSetting);

    [MenuItem(Item)]
    private static void Toggle() => EditorPrefs.SetBool(FootInput.ControllersAsFeetSetting, !IsOn);

    [MenuItem(Item, true)]
    private static bool ShowTick()
    {
        Menu.SetChecked(Item, IsOn);
        return true;
    }
}
