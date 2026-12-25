using System.Collections;
using UnityEngine;

public class UpsideDownSpike : MonoBehaviour
{
    [Header("Trap Settings")]
    public float windUpDistance = 0.5f; // How far it pulls up into the ceiling
    public float windUpSpeed = 3f;      // How fast it pulls back
    public float dropDistance = 4f;     // How far down it slams
    public float dropSpeed = 20f;       // The speed of inevitable doom

    private bool isTriggered = false;
    private Vector3 startPosition;

    void Start()
    {
        // Remember where the spikes started so we can calculate the drop
        startPosition = transform.position;
    }

    // Your invisible trigger box will call this method!
    public void SpringTrap()
    {
        if (!isTriggered)
        {
            isTriggered = true;
            StartCoroutine(SpikeAttack());
        }
    }

    IEnumerator SpikeAttack()
    {
        // PHASE 1: The Wind-Up (Move up slightly)
        Vector3 windUpTarget = startPosition + (Vector3.up * windUpDistance);
        
        while (Vector3.Distance(transform.position, windUpTarget) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, windUpTarget, windUpSpeed * Time.deltaTime);
            yield return null; // Wait for the next frame
        }

        // A tiny pause for maximum panic
        yield return new WaitForSeconds(0.1f);

        // PHASE 2: The Slam (Violently move down)
        Vector3 dropTarget = startPosition + (Vector3.down * dropDistance);
        
        while (Vector3.Distance(transform.position, dropTarget) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, dropTarget, dropSpeed * Time.deltaTime);
            yield return null;
        }
    }
}