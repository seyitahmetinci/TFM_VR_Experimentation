using UnityEngine.InputSystem;

public class FuncionamientoPistola : Gun
{
    public InputActionProperty shootAction;
    private bool wasPressed;
    private void Update()
    {
        bool isPressed = shootAction.action.ReadValue<float>() == 1;
        if (isPressed && !wasPressed) Shoot();
        wasPressed = isPressed;
    }
}
