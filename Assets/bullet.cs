using UnityEngine;

public class bullet : MonoBehaviour
{
    public int speed;

    private Rigidbody2D rb;

    public float minSpread, maxSpread;

    public GameObject bulletExplosion;

    public float range;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector3 currentRotation = transform.eulerAngles;
        float rot = Random.Range(-minSpread, maxSpread);
        float newRotation = currentRotation.z + (rot * speed);
        transform.eulerAngles = new Vector3(0f, 0f, newRotation);

    }

    // Update is called once per frame
    void Update()
    {
        range -= Time.deltaTime;

        rb.linearVelocity = speed * transform.right;

        if (range <= 0)
        {
            Instantiate(bulletExplosion, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            //Hurt Enemy
        }

        Instantiate(bulletExplosion, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
