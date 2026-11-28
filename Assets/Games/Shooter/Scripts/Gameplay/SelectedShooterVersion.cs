using TFM.Shooter;
using UnityEngine;

public static class SelectedShooterVersion
{
    private const string MenuKey = "ObjectToActivate";   // the menu saves its choice under this key

    public static ShooterVersion Current
    {
        get
        {
            var saved = PlayerPrefs.GetString(MenuKey, "");
            return ShooterVersions.FromMenuName(saved);
        }
    }
}