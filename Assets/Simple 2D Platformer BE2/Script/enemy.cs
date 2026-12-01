using UnityEngine;

public class enemy : MonoBehaviour
{
    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;

    public float time;
    public float speed = 2f;
    int direction = 1;
    public bool isRange;
    public GameObject bulletPrefab;
    Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPos = transform.localPosition;
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        rigid.linearVelocityX = direction * speed;
    }

    public void ResetEnemy()
    {
        CancelInvoke();

        transform.localPosition = startPos;
        rigid.linearVelocity = Vector2.zero;
        direction = 1;
        spriteRenderer.flipX = (direction == 1);

        InvokeRepeating("Turn", time, time);
       
    }

    void Turn()
    {
        direction *= -1;
        spriteRenderer.flipX = (direction == 1);
    }
}
