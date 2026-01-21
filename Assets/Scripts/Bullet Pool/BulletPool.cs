using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    private List<GameObject> bulletPool;
    void Start()
    {
        bulletPool = new List<GameObject>();
    }

    public GameObject GetAvailableBullet()
    {
        for (int i = 0; i < bulletPool.Count; i++)
        {
            GameObject bullet = bulletPool[i];
            if (!bullet.activeInHierarchy)
            {
                return bullet;
            }
        }
        GameObject newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bulletPool.Add(newBullet);
        return newBullet;
    }
}
