using UnityEngine;
using UnityEngine.InputSystem;

public class FuncionamientoPistola : Gun
{
    private const float FullyPressed = 1f;
    [SerializeField] private InputActionProperty shootAction;
    private bool wasPressed;
    private void Update()
    {
        bool isPressed = shootAction.action.ReadValue<float>() == FullyPressed;
        if (isPressed && !wasPressed) Shoot();
        wasPressed = isPressed;
    }
}
