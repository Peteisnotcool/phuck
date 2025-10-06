using UnityEngine;

public class meleeEnemy : enemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(player);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public override void Attack()
    {
        Debug.Log("attack");
    }

}
