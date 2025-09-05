using System.Collections;
using UnityEngine;

public class topDownPlayer : MonoBehaviour
{

    private Vector2 moveInput;
    public float speed;
    private Rigidbody2D rb;

    private Camera cam;

    public GameObject ArmGO;
    public Transform Arm;
    private Animator anim;

    private float orgSpeed, slowSpeed;

    [HideInInspector]
    public bool isRolling;

    public float rollingSpeed;
    public float rollTime;
    public float timeBetweenRolls;
    private float rollTimer;

    [HideInInspector]
    public bool canMove;
    

    public static topDownPlayer instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        cam = Camera.main;
        orgSpeed = speed;
        rollTimer = timeBetweenRolls;
        slowSpeed = orgSpeed - 2f;
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {

        if(playerHealthController.instance.currentHealth == 0)
        {
            canMove = false;
        }

        if (canMove == true)
        {

            Vector2 mousepos = Input.mousePosition;
            Vector2 screenpos = cam.WorldToScreenPoint(transform.localPosition);
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
            moveInput.Normalize();
            rb.linearVelocity = moveInput * speed;

            if (Input.GetKeyDown(KeyCode.Space) && !isRolling && rollTimer <= 0)
            {
                StartCoroutine(roll());
            }

            if(rollTimer > 0)
            {
                rollTimer -= Time.deltaTime;
            }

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

    IEnumerator roll()
    {
        ArmGO.SetActive(false);
        anim.SetTrigger("startRoll");
        speed = rollingSpeed;
        isRolling = true;
        playerHealthController.instance.isInvincable = true;

        yield return new WaitForSeconds(rollTime);

        speed = orgSpeed;
        isRolling = false;
        playerHealthController.instance.isInvincable = false;
        rollTimer = timeBetweenRolls;
        ArmGO.SetActive(true);
        Debug.Log("roll finished");
        yield return null;
    }



}
