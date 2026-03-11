using UnityEngine;

public class Knife : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 3f;

    void Start()
    {

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.gravityScale = 0;

        Destroy(gameObject, lifeTime); 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthManager hm = other.GetComponent<HealthManager>();
            if (hm != null) hm.TakeDamage(damage);
            Destroy(gameObject); 
        }

        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}