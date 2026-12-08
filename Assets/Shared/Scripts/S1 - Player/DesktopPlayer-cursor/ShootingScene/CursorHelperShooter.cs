using UnityEngine;

public class CursorHelperShooter : MonoBehaviour
{
    private void Start()
    {
        HideCursor();
    }

    public void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
