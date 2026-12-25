using UnityEngine;

public class DroppingPlatform : MonoBehaviour
{
    [Header("Drag the FakePlatform here!")]
    public Rigidbody2D platformRb;

    void OnTriggerEnter2D(Collider2D other)
    {
        // When the player hits the invisible mid-air trigger...
        if (other.CompareTag("Player"))
        {
            // We change the platform to Dynamic, meaning gravity instantly takes over!
            platformRb.bodyType = RigidbodyType2D.Dynamic;
            
            // Let's make it fall extra fast so they can't possibly save themselves
            platformRb.gravityScale = 4f; 
        }
    }
}