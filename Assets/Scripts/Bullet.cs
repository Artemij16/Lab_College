using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 150f;
    public Rigidbody rb;
    public int damage = 10;

    void Start()
    {
        rb.velocity = transform.forward * speed;

        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter(Collider other)
    {

        Debug.Log("Попал в " + other.name);
        Destroy(gameObject);
    }
}