using UnityEngine.InputSystem;

// Switches the desktop devices (keyboard, mouse, touch, pen) and the XR devices on or off,
// so only the family of the chosen mode can act on menus and in the games
public static class InputDeviceGate
{
    public static void EnableDesktop(bool enable)
    {
        // Every device of these kinds, not only the one used last, so none stays switched off
        foreach (var device in InputSystem.devices)
            if (device is Keyboard || device is Mouse || device is Pen || device is Touchscreen)
                Toggle(device, enable);
    }

    public static void EnableXR(bool enable)
    {
        foreach (var device in InputSystem.devices)
        {
            // Headset, controllers and other tracked devices; the layout name catches XR devices of other types
            if (device is TrackedDevice || device.layout.Contains("XR"))
                Toggle(device, enable);
        }
    }

    private static void Toggle(InputDevice device, bool enable)
    {
        if (enable) InputSystem.EnableDevice(device);
        else InputSystem.DisableDevice(device);
    }
}
