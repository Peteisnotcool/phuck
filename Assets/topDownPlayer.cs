using UnityEngine;

public class topDownPlayer : MonoBehaviour
{
    private Vector2 moveInput;
    public float speed;
    private Rigidbody2D rb;

    private Camera cam;

    public Transform Arm;

    private float orgSpeed, slowSpeed;

    private bool canMove;

    public static topDownPlayer instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        orgSpeed = speed;
        slowSpeed = orgSpeed - 2f;
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove == true)
        {

            Vector2 mousepos = Input.mousePosition;
            Vector2 screenpos = cam.WorldToScreenPoint(transform.localPosition);
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
            moveInput.Normalize();
            rb.linearVelocity = moveInput * speed;


            if (mousepos.x < screenpos.x)
            {
                transform.localScale = new Vector3(-1, 1, 0);
                Arm.localScale = new Vector3(-.75f, -.75f, 1f);
            }
            else
            {
                transform.localScale = new Vector3(1, 1, 0);
                Arm.localScale = new Vector3(.75f, .75f, 1f);
            }
            if (mousepos.y < screenpos.y)
            {
                GunController.instance.sr.sortingOrder = 3;
            }
            else
            {
                GunController.instance.sr.sortingOrder = 1;
            }

            Vector2 offset = new Vector2(mousepos.x - screenpos.x, mousepos.y - screenpos.y);
            float angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
            Arm.rotation = Quaternion.Euler(0, 0, angle);

        }
    }
}
