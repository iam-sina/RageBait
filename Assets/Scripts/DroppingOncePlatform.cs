using System.Collections;
using UnityEngine;

public class DroppingOncePlatform : MonoBehaviour
{
    [Header("Platform Settings")]
    public Rigidbody2D platformRb;
    public float timeUntilReset = 2f; // How long it stays fallen

    private Vector2 startPosition;
    private Collider2D triggerCollider;

    void Start()
    {
        // Remember exactly where the platform started
        startPosition = platformRb.transform.position;
        
        // Grab the trigger collider so we can disable it later
        triggerCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // When the player hits the invisible tripwire
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(DropAndReturn());
        }
    }

    IEnumerator DropAndReturn()
    {
        // 1. Turn off this trigger so the trap only works ONCE
        triggerCollider.enabled = false;

        // 2. Turn on gravity to make the platform drop
        platformRb.bodyType = RigidbodyType2D.Dynamic;

        // 3. Wait for the specified amount of seconds
        yield return new WaitForSeconds(timeUntilReset);

        // 4. Freeze the platform again
        platformRb.bodyType = RigidbodyType2D.Kinematic;
        platformRb.velocity = Vector2.zero; // Stop it from falling

        // 5. Teleport it back to its original position
        platformRb.transform.position = startPosition;
    }
}