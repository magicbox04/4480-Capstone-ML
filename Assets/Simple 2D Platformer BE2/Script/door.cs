using UnityEngine;

public class door : MonoBehaviour
{
    public gameManager manager; 

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (manager.TryClear())
            {
            }
        }
    }
}
