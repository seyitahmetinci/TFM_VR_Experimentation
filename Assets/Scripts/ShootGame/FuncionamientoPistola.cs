using UnityEngine;
using UnityEngine.InputSystem;

public class FuncionamientoPistola : Gun
{
    public GameObject bulletPrefab;
    public InputActionProperty shootAction;
    public bool disparo = false;
    public bool disparado = true;

    protected override void Update()
    {
        base.Update();

        float shoot = shootAction.action.ReadValue<float>();
        if (shoot == 1)
            disparo = true;
        else
        {
            disparo = false;
            disparado = true;
        }

        if (disparo && disparado)
        {
            Shoot();
            disparado = false;
        }
    }
}
