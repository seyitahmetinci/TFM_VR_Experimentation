using UnityEngine;
using UnityEngine.InputSystem;

public class FuncionamientoPistola : Gun
{
    [SerializeField] private InputActionProperty shootAction;
    private bool wasPressed;
    private void Update()
    {
        bool isPressed = shootAction.action.ReadValue<float>() == 1;
        if (isPressed && !wasPressed) Shoot();
        wasPressed = isPressed;
    }
}
