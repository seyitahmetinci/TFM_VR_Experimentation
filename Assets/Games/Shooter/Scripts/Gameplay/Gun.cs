using UnityEngine;
using System;

public abstract class Gun : MonoBehaviour
{
    public event Action<GameObject> Fired;
    [SerializeField] private GameObject bulletPrefab;
    private const int PoolSize = 20;
    private BulletPool pool;

    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private float bulletSpeed = 10;
    [SerializeField] private GameObject hint;

    protected virtual void Start()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning($"No bullet assigned on {name}, so this gun cannot fire.");
            return;
        }

        pool = new BulletPool(bulletPrefab, PoolSize);

        if (hint != null) hint.SetActive(true);
    }

    protected void Shoot()
    {
        if (pool == null) return;

        var bullet = pool.Get();
        bullet.transform.position = bulletSpawnPoint.position;
        bullet.transform.rotation = bulletSpawnPoint.rotation;
        bullet.SetActive(true);
        bullet.GetComponent<Rigidbody>().linearVelocity = bulletSpawnPoint.forward * bulletSpeed;
        Fired?.Invoke(bullet);
    }
}
