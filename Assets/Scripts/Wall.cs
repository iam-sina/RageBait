using UnityEngine;
using System.Collections;

public class Wall : MonoBehaviour
{
    public Rigidbody2D trapRb;
    public float riseHeight = 4f;
    public float riseSpeed = 15f;
    public float sweepDistance = 10f;
    public float sweepSpeed = 10f;
    public bool sweepLeft = true; 

    private bool hasTriggered = false;
    private Vector2 startingPos;

    void Start()
    {
        if (trapRb != null)
        {
            startingPos = trapRb.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            StartCoroutine(ActivateSweeper());
        }
    }

    private IEnumerator ActivateSweeper()
    {
        // Phase 1: Rise violently out of the ground
        Vector2 targetRisePos = startingPos + new Vector2(0, riseHeight);
        while (Vector2.Distance(trapRb.position, targetRisePos) > 0.1f)
        {
            Vector2 newPos = Vector2.MoveTowards(trapRb.position, targetRisePos, riseSpeed * Time.deltaTime);
            trapRb.MovePosition(newPos);
            yield return new WaitForFixedUpdate(); 
        }

        // Phase 2: Sweep them into the void
        float direction = sweepLeft ? -1f : 1f;
        Vector2 targetSweepPos = targetRisePos + new Vector2(sweepDistance * direction, 0);

        while (Vector2.Distance(trapRb.position, targetSweepPos) > 0.1f)
        {
            Vector2 newPos = Vector2.MoveTowards(trapRb.position, targetSweepPos, sweepSpeed * Time.deltaTime);
            trapRb.MovePosition(newPos);
            yield return new WaitForFixedUpdate();
        }
    }
}