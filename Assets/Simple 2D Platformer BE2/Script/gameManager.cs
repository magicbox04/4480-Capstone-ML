using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using System;

public class gameManager : MonoBehaviour
{
    public float timer;
    public bool hasKey;
    bool isRunning;

    public float timeLimit;
    public player agent;
    public Transform spawnPoint;

    public StageInfo[] stages;
    public int defaultStage = 1;
    public StageInfo current;
    public int keyIndex = -1;

    public void ResetArea()
    {
        int stage = (int)Academy.Instance.EnvironmentParameters.GetWithDefault("stage", defaultStage);
        
        
        for (int i = 0; i < stages.Length; i++)
        {
            stages[i].gameObject.SetActive(i == stage - 1);
        }
        current = stages[stage - 1];
        timeLimit = current.timeLimit;
        if (current.randomKey && current.keySpawns.Length > 0)
        {
            keyIndex = UnityEngine.Random.Range(0, current.keySpawns.Length);
            current.key.transform.position = current.keySpawns[keyIndex].position;
        }
        else
        {
            keyIndex = -1;
        }
        foreach (Checkpoint cp in current.GetComponentsInChildren<Checkpoint>())
        {
            cp.ResetCheckpoint();
        }

        foreach (enemy e in current.GetComponentsInChildren<enemy>())
        {
            e.ResetEnemy();
        }

        timer = timeLimit;
        hasKey = false;
        isRunning = true;
        current.key.SetActive(true);
        current.lockObject.SetActive(true);
    }

    void FixedUpdate()
    {
       
        if (isRunning)
        {
            timer -= Time.fixedDeltaTime;
            if (timer <= 0f)
            {
                isRunning = false;
                agent.OnTimeOut();
            }
        }
    }

    public void GetKey()
    {
        hasKey = true;
        current.lockObject.SetActive(false);
        current.key.SetActive(false);
        agent.OnKeyCollected();
    }

    public bool TryClear()
    {
        if (!hasKey || !isRunning) 
        { 
            return false; 
        }

        isRunning = false;
        agent.OnClear();
        return true;
    }
}
