using UnityEngine;

public abstract class enemy : MonoBehaviour
{
    [Header("Stats")]
    public float health = 100f;
    public float speed = 2f;
   // public float detectionRange = 5f;
    public float attackRange = 1f;
    public float attackCooldown = 1f;
    private float timeBetweenAttacks;

    protected Transform player;
    protected Rigidbody2D rb;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        timeBetweenAttacks = attackCooldown;
    }


    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if(distance <= attackRange)
        {
            if (timeBetweenAttacks <= 0)
            {
                Attack();
            }
        }

        if(distance >= attackRange)
        {
            movePlayer();
        }

    }


    public void movePlayer()
    {
        Vector2 direction = (transform.position - player.position).normalized;
        rb.MovePosition(rb.position + direction * speed * Time.deltaTime);
        //transform.position = Vector3.Lerp(transform.position, direction, speed).normalized;
    }

    public abstract void Attack();
}
