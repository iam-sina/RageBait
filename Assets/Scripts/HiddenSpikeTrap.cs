using UnityEngine;

public class HiddenSpikeTrap : MonoBehaviour
{
    public GameObject spikeToMove; 
    public float speed = 15f; 
    public float riseAmount = 1.5f; 

    private bool isTriggered = false;
    private Vector3 startPosition;
    private Vector3 targetPosition;

    void Start()
    {
        // Remember exactly where the spike is buried
        startPosition = spikeToMove.transform.position;
        // Calculate the attack height
        targetPosition = startPosition + new Vector3(0, riseAmount, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Player steps in, spike goes up!
        if (other.CompareTag("Player"))
        {
            isTriggered = true; 
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Player leaves the trigger, spike hides again!
        if (other.CompareTag("Player"))
        {
            isTriggered = false;
        }
    }

    void Update()
    {
        if (isTriggered)
        {
            // Attack!
            spikeToMove.transform.position = Vector3.MoveTowards(spikeToMove.transform.position, targetPosition, speed * Time.deltaTime);
        }
        else
        {
            // Retreat!
            spikeToMove.transform.position = Vector3.MoveTowards(spikeToMove.transform.position, startPosition, speed * Time.deltaTime);
        }
    }
}