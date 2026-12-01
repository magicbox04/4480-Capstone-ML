using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class player : Agent
{

    public float maxSpeed;
    public float jumpPower;
    public bool isJump = false;
    bool prevJump = false;
    int jumpCount = 0;
    public float fallLimitY = -10f;
    int prevMove = 1;
    Vector2 lastToKey;
    Vector2 lastToDoor;

    public gameManager manager;
    public Transform respawnPoint;
    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    Animator animator;
    public float mapScale = 20f;

    public bool defaultShaped = false;
    bool shaped;

    public override void Initialize()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var direction = actionsOut.DiscreteActions;

        float h = Input.GetAxisRaw("Horizontal");
        if (h < 0)
        {
            direction[0] = 0;
        }
        else if (h > 0)
        {
            direction[0] = 2;
        }
        else 
        {
            direction[0] = 1; 
        }

        if (Input.GetButton("Jump")) 
        {
            direction[1] = 1; 
        }
        else 
        {
            direction[1] = 0; 
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        int move = actions.DiscreteActions[0];

        float h = 0f;
        if (move == 0)
        {
            h = -1f;
        }
        else if (move == 2)
        {
            h = 1f;
        }

        rigid.AddForce(Vector2.right * h, ForceMode2D.Impulse);


        if (rigid.linearVelocityX > maxSpeed)
        {
            rigid.linearVelocity = new Vector2(maxSpeed, rigid.linearVelocityY);
        }
        else if (rigid.linearVelocityX < maxSpeed * (-1))
        {
            rigid.linearVelocity = new Vector2(maxSpeed * (-1), rigid.linearVelocityY);
        }

        bool jump = actions.DiscreteActions[1] == 1;
        if (jump && !prevJump && jumpCount < 2)
        {
            rigid.linearVelocityY = 0;
            rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            jumpCount++;
            isJump = true;
        }

        prevJump = jump;
        if (prevMove != 1 && move == 1)
        {
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.normalized.x * 0.5f, rigid.linearVelocityY);

        }
        prevMove = move;

        if (shaped) 
        { 
            AddReward(-0.01f * Time.fixedDeltaTime); 
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(rigid.linearVelocityX / maxSpeed);
        sensor.AddObservation(Mathf.Clamp(rigid.linearVelocityY / 20f, -1f, 1f));

        sensor.AddObservation(jumpCount / 2f);

        sensor.AddObservation(manager.hasKey ? 1f : 0f);

        sensor.AddObservation(manager.timer / manager.timeLimit);

        Vector2 playerPos = transform.position;
        Vector2 toKey = (Vector2)manager.current.key.transform.position - playerPos;
        sensor.AddObservation(toKey / mapScale);

        Vector2 toDoor = (Vector2)manager.current.door.position - playerPos;
        sensor.AddObservation(toDoor / mapScale);
        lastToKey = toKey;
        lastToDoor = toDoor;
        Vector2 fromSpawn = playerPos - (Vector2)manager.current.spawnPoint.position;
        sensor.AddObservation(fromSpawn / mapScale);
        // Debug.Log($"keyLocation {toKey / mapScale}, DoorLocation {toDoor / mapScale}, MyLocation {fromSpawn / mapScale}");
    }
    void OnDrawGizmos()
    {
        Vector3 me = transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(me, me + (Vector3)lastToKey);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(me, me + (Vector3)lastToDoor);
    }
    private void Update()
    {

        if (transform.position.y < fallLimitY)
        {
            Die();
        }

        if (Mathf.Abs(rigid.linearVelocityX) > 0.1f)
        {
            spriteRenderer.flipX = rigid.linearVelocityX < 0;
        }

        animator.SetBool("isWalking", Mathf.Abs(rigid.linearVelocityX) > 0.3f);
        animator.SetBool("isJumping", isJump);
    }

    void FixedUpdate()
    {
        if (rigid.linearVelocityY < 0)
        {
            Debug.DrawRay(rigid.position, Vector2.down, Color.green); 

            RaycastHit2D rayHit = Physics2D.Raycast(rigid.position, Vector2.down, 1f, LayerMask.GetMask("Platform"));

            if (rayHit.collider != null)
            {

                if (rayHit.distance < 1.0f)
                {
                    isJump = false;
                    jumpCount = 0;
                }
            }
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Spike"))
        {
            Die();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.CompareTag("Spike"))
        {
            Die();
        }
    }

    public override void OnEpisodeBegin()
    {
        shaped = Academy.Instance.EnvironmentParameters.GetWithDefault("shaped", defaultShaped ? 1f : 0f) > 0.5f;
        manager.ResetArea();

        transform.position = manager.current.spawnPoint.position;
        rigid.linearVelocity = Vector2.zero;
        isJump = false;
        jumpCount = 0;

        prevJump = false;
        prevMove = 1;
    }

    public void Die()
    {
        AddReward(-1f);
        RecordResult(false, "Death");
        EndEpisode();
    }

    public void OnClear()
    {
        AddReward(1f);
        RecordResult(true, "Clear");
        EndEpisode();
    }

    public void OnTimeOut()
    {
        AddReward(-1f);
        RecordResult(false, "TimeOut");
        EndEpisode();
    }

    public void OnKeyCollected()
    {
        if (shaped) AddReward(0.1f);
    }

    public void OnCheckpoint()
    {
        if (shaped) AddReward(0.1f);
    }

    void RecordResult(bool success, string cause)
    {
        var stats = Academy.Instance.StatsRecorder;
        stats.Add("Env/Success", success ? 1f : 0f);
        stats.Add("Env/Cause_Clear", cause == "Clear" ? 1f : 0f);
        stats.Add("Env/Cause_Death", cause == "Death" ? 1f : 0f);
        stats.Add("Env/Cause_TimeOut", cause == "TimeOut" ? 1f : 0f);


        if (success)
        {
            stats.Add("Env/ClearTime", manager.timeLimit - manager.timer);

        }

        if (manager.keyIndex >= 0)
        {
            stats.Add($"Env/Key{manager.keyIndex + 1}_Success", success ? 1f : 0f);

        }
    }
}
