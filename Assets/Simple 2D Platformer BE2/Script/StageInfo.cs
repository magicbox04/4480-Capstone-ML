using UnityEngine;

public class StageInfo : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject key;
    public Transform door;
    public GameObject lockObject;
    public float timeLimit = 60f;
    public bool randomKey = false;
    public Transform[] keySpawns;
}
