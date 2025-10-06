using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class loadScene2D : MonoBehaviour
{
    //public Collider cldr;
    public bool playerInZone = false;
    public string locationName;
    public string flavortext;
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            text.text = flavortext;
            playerInZone = true;
            Debug.Log("playerinzone");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            text.text = locationName;
            playerInZone = false;
        }
    }

}
