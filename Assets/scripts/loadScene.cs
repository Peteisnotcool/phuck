using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class loadScene : MonoBehaviour
{
    //public Collider cldr;
    public bool playerInZone = false;
    public string locationName;
    public Text text;
    public string sceneToLoad;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = locationName;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInZone)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                SceneManager.LoadScene(sceneToLoad);
            }
        }
    }

     void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            text.text = "Press E to Enter";
            playerInZone = true;
            Debug.Log("playerinzone");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            text.text = locationName;
            playerInZone = false;
        }
    }

}
