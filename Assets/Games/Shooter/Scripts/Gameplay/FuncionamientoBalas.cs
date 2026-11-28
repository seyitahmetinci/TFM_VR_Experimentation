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
        if (!collision.gameObject.TryGetComponent(out IShootable shootable)) return;

        shootable.TakeHit();
        gameObject.SetActive(false);
    }
}
