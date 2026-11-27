using UnityEngine;

public abstract class Gun : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    private const int PoolSize = 20;
    private BulletPool pool;

    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private float bulletSpeed = 10;

    void Awake()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning($"No bullet assigned on {name}, so this gun cannot fire.");
            return;
        }

        pool = new BulletPool(bulletPrefab, PoolSize);
    }

    protected void Shoot()
    {
        if (pool == null) return;

        Debug.Log("Shoot");
        var bullet = pool.Get();
        bullet.transform.position = bulletSpawnPoint.position;
        bullet.transform.rotation = bulletSpawnPoint.rotation;
        bullet.SetActive(true);
        bullet.GetComponent<Rigidbody>().linearVelocity = bulletSpawnPoint.forward * bulletSpeed;
    }
}
