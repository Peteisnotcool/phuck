using System.Collections;
using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;

public class playerController : MonoBehaviour
{
    public float speed;
    public float groundDist;

    public LayerMask terrainLayer;
    public Rigidbody rb;
    public SpriteRenderer srfront;
    public SpriteRenderer srback;

    public CinemachineFollow cam;
    public Transform campos;

    private Vector3 targetoffset;
    private Vector3 targetrotation;

    public float rotSpeed;
    private Vector3 moveDirc;
    private bool isrot;

    private bool facingBack = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        Vector3 castPos = transform.position;
        castPos.y += 1;
        if (Physics.Raycast(castPos, -transform.up, out hit, Mathf.Infinity, terrainLayer))
        {
            if (hit.collider != null)
            {
                Vector3 movePos = transform.position;
                movePos.y = hit.point.y + groundDist;
                transform.position = movePos;
            }
        }




        if (Input.GetKeyDown(KeyCode.K) && !isrot && facingBack)
        {
            /*
            targetoffset = new Vector3(0, 0, 10);
            targetrotation = new Vector3(0f, 180f, 0f);
            cam.FollowOffset = Vector3.Lerp(cam.FollowOffset, targetoffset, Time.deltaTime * rotSpeed);
            campos.rotation = Quaternion.Slerp(campos.rotation, quaternion.Euler(targetrotation), Time.deltaTime * rotSpeed);
            */
            StartCoroutine(SmoothTransition(new Vector3(0, 0, 10), new Vector3(0f, 180f, 0f), rotSpeed));
            facingBack = false;
        }

        if (Input.GetKeyDown(KeyCode.L) && !isrot && !facingBack)
        {
           /* targetoffset = new Vector3(0, 0, -10);
            targetrotation = new Vector3(0f, 0, 0f);
            cam.FollowOffset = Vector3.Lerp(cam.FollowOffset, targetoffset, Time.deltaTime * rotSpeed);
            campos.rotation = Quaternion.Slerp(campos.rotation, quaternion.Euler(targetrotation), Time.deltaTime * rotSpeed);*/
            StartCoroutine(SmoothTransition(new Vector3(0, 0, -10), new Vector3(0f, 0f, 0f), rotSpeed));
            facingBack = true;

        }


        if (Input.GetKey(KeyCode.Space))
        {
            if (facingBack == true)
            {
                StartCoroutine(SmoothTransition(new Vector3(0, 0, 10), new Vector3(0f, 180f, 0f), rotSpeed));
                facingBack = false;
            }
            else if (facingBack == false)
            {
                StartCoroutine(SmoothTransition(new Vector3(0, 0, -10), new Vector3(0f, 0f, 0f), rotSpeed));
                facingBack = true;
            }

        }


        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        if (facingBack == true)
        {
            moveDirc = new Vector3(x, 0, y);
            if (Input.GetKeyDown(KeyCode.W))
            {

                srback.sortingOrder = 0;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {

                srback.sortingOrder = -1;

            }

            if (x != 0 && x < 0)
            {
                srfront.flipX = true;
                srback.flipX = true;
            }
            else if (x != 0 && x > 0)
            {
                srfront.flipX = false;
                srback.flipX = false;
            }

        }
        else if (facingBack == false)
        {
            moveDirc = new Vector3(-x, 0, -y);
            if (Input.GetKeyDown(KeyCode.W))
            {

                srfront.sortingOrder = -1;

            }

            if (Input.GetKeyDown(KeyCode.S))
            {

                srfront.sortingOrder = 0;

            }
            if (-x != 0 && -x < 0)
            {
                srfront.flipX = true;
                srback.flipX = true;
            }
            else if (-x != 0 && -x > 0)
            {
                srfront.flipX = false;
                srback.flipX = false;
            }
        }
        rb.linearVelocity = moveDirc * speed;



        /*if (x != 0 && x < 0)
        {
            srfront.flipX = true;
            srback.flipX = true;
        }
        else if (x != 0 && x > 0)
        {
            srfront.flipX = false;
            srback.flipX = false;
        }*/
    }



    IEnumerator SmoothTransition(Vector3 newOffset, Vector3 newRotation, float duration)
    {
        isrot = true;

        Vector3 startOffset = cam.FollowOffset;
        Quaternion startRot = campos.rotation;

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            Debug.Log((t.ToString()));
            float normalized = t / duration;

            cam.FollowOffset = Vector3.Lerp(startOffset, newOffset, normalized);
            campos.rotation = Quaternion.Slerp(startRot, Quaternion.Euler(newRotation), normalized);

            isrot = false;
            yield return null;
        }


    }
}
