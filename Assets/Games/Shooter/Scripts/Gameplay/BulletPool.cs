using System.Collections.Generic;
using UnityEngine;

public class BulletPool
{
    private readonly GameObject prefab;
    private readonly List<GameObject> bullets = new List<GameObject>();

    public BulletPool(GameObject prefab, int size)
    {
        this.prefab = prefab;

        for (int i = 0; i < size; i++)
        {
            CreateBullet();
        }
    }

    public GameObject Get()
    {
        foreach (GameObject bullet in bullets)
        {
            if (!bullet.activeInHierarchy)
            {
                return bullet;
            }
        }

        return CreateBullet();
    }

    private GameObject CreateBullet()
    {
        GameObject bullet = Object.Instantiate(prefab);
        bullet.SetActive(false);
        bullets.Add(bullet);
        return bullet;
    }
}
