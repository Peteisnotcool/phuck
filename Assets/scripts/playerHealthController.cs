using UnityEngine;

public class playerHealthController : MonoBehaviour
{
    public int maxHealth;
    [HideInInspector]
    public int currentHealth;

    [HideInInspector]
    public bool isInvincable;

    public static playerHealthController instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void damagePlayer(int damageAmt)
    {
        if (isInvincable == false)
        {
            currentHealth -= damageAmt;
        }
    }

    


}
