using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 5f;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Fire(Vector2 dir)
    {
        GetComponent<Rigidbody2D>().linearVelocity = dir.normalized * speed;
        GetComponent<SpriteRenderer>().flipX = dir.x < 0;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
