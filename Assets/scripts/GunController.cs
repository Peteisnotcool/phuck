using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    public enum gunType
    {
        Pistol,
        Sniper,
        Shotgun,
        AutoMatic,
        Special
    }
    public int MaxAmmo;
    private int currentAmmo;
    public int ReloadTime;

    public float timeBetweenShoots;
    private float shotTimer;

    public int minJamtime, MaxJamTime;

    public int ChanceToJam;
    private bool isJammed;
    private int ShotCounter;

    public GameObject bulletToFire;
    //public GameObject Shell;
    public Transform shotPoint;
    //public Transform Chamber;

    private bool isRealoading;

    private Animator anim;
    [HideInInspector]
    public SpriteRenderer sr;

    private bool canShoot;

    public static GunController instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        currentAmmo = MaxAmmo;
        // Hud.instance.AmmoText.text = currentAmmo + "/" + MaxAmmo;
        shotTimer = timeBetweenShoots;
        canShoot = true;

    }


    void Update()
    {

        if (topDownPlayer.instance.canMove == true && topDownPlayer.instance.isRolling == false)
        {

            shotTimer -= Time.deltaTime;
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
            {
                if (shotTimer <= 0)
                {
                    if (currentAmmo >= 1)
                    {
                        if (canShoot == true)
                            shoot();

                    }
                }

            }



            if (Input.GetKeyDown(KeyCode.R))
            {
                if (isRealoading != true)
                {
                    StartCoroutine(Reload());
                }
            }

            if (currentAmmo <= 0)
            {
                if (isRealoading != true)
                {
                    StartCoroutine(Reload());
                }
            }

            if (isJammed == true)
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    StartCoroutine(unJam());
                }
            }

            if (ShotCounter >= 30)
            {
                int JamChance = Random.Range(0, 100);

                if (JamChance <= ChanceToJam)
                {
                    canShoot = false;
                    isJammed = true;
                    Debug.LogWarning("Gun Jammed");
                }
                ShotCounter = 0;
            }
        }

    }


    void shoot()
    {
        anim.SetTrigger("Shoot");
        Instantiate(bulletToFire, shotPoint.position, shotPoint.rotation);
        currentAmmo--;
        ShotCounter++;
        shotTimer = timeBetweenShoots;
        //CineMachineShake.instace.ShakeCamera(.5f, .5f);
        //  Hud.instance.AmmoText.text = currentAmmo + "/" + MaxAmmo;

    }

    IEnumerator Reload()
    {
        isRealoading = true;
        canShoot = false;
        yield return new WaitForSeconds(ReloadTime);
        currentAmmo = MaxAmmo;
        // Hud.instance.AmmoText.text = currentAmmo + "/" + MaxAmmo;
        canShoot = true;
        isRealoading = false;
    }

    IEnumerator unJam()
    {
        int JamTime = Random.Range(minJamtime, MaxJamTime);
        yield return new WaitForSeconds(JamTime);
        // Hud.instance.AmmoText.text = currentAmmo + "/" + MaxAmmo;
        canShoot = true;
        isJammed = false;
    }


}
