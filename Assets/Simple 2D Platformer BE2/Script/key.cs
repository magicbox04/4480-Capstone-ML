using UnityEngine;

public class key : MonoBehaviour
{
    public gameManager manager;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            manager.GetKey();

        }
    }
}
