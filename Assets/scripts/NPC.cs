using UnityEngine;
using Yarn.Unity;

public class NPC : MonoBehaviour
{
    public string dialougeNode;
    public DialogueRunner dialogueRunner;
    public GameObject speechBubble;
    public GameObject pressE;
    private bool playerInZone;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (playerInZone == true)
        {
            speechBubble.SetActive(false);
            pressE.SetActive(true);
            if (playerInZone == true && Input.GetKeyDown(KeyCode.E))
            {
                TriggerDialogue();
                pressE.SetActive(false);
            }
        }

        if (playerInZone == false)
        {
            speechBubble.SetActive(true);
            pressE.SetActive(false);
        }
    }

    public void TriggerDialogue()
    {
        if (dialogueRunner != null && !dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.StartDialogue(dialougeNode);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("inzone");
            playerInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("outzone");
            playerInZone = false;
        }
    }


    [YarnCommand("switchcamera")]
    public void switchcamera()
    {
        Debug.Log("switch camera command executed");
    }


}
