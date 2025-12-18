using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public Animator animator;

    [Header("Настройки оружия")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float fireRate = 0.1f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetButton("Fire1"))
        {
            animator.SetBool("IsFiring", true);

            if (Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + fireRate;

                Shoot();
            }
        }
        else
        {
            animator.SetBool("IsFiring", false);
        }
    }

    void Shoot()
    {
        Debug.Log("Выстрел! Время: " + Time.time);
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}