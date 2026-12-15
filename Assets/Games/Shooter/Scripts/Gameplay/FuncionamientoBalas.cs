using UnityEngine;

public class FuncionamientoBalas : MonoBehaviour
{
    [SerializeField] private float lifetimeSeconds;

    private float spawnTime;

    private void OnEnable() => spawnTime = Time.time;

    private void Update()
    {
        if (Time.time > spawnTime + lifetimeSeconds) gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out IShootable shootable)) shootable.TakeHit();

        // The bullet stops at whatever it hits. Left alive it would skid along the floor until its time runs out.
        gameObject.SetActive(false);
    }
}
