using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    bool passed;
    public bool requireKey = false;
    public int forKey = 0;

    public void ResetCheckpoint()
    {
        passed = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (passed) return;

        player p = collision.GetComponentInParent<player>();
        if (p == null) return;
        if (forKey > 0 && p.manager.keyIndex != forKey - 1) return;
        if (requireKey && !p.manager.hasKey) return;
        passed = true;
        p.OnCheckpoint();
    }

    void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box == null) return;

        Gizmos.color = passed ? Color.green : Color.red;
        Gizmos.DrawWireCube(transform.position + (Vector3)box.offset, box.size);
    }
}
