using UnityEngine;
using System.Collections;

public class TurretSpawner : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireRate = 2.0f;
    public float projectileSpeed = 10.0f;

    public float destroyDelay = 3.0f;

    public Transform firePoint;

    private float nextFireTime;

    void Start()
    {
        if (firePoint == null)
        {
            firePoint = this.transform;
        }
        nextFireTime = Time.time;
    }

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Projectile Prefab не заданий у Turret Spawner.");
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = projectile.AddComponent<Rigidbody>();
        }

        rb.velocity = firePoint.forward * projectileSpeed;

        Destroy(projectile, destroyDelay);

        Debug.Log($"Створено снаряд і заплановано його знищення через {destroyDelay} с.");
    }
}