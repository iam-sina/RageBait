using UnityEngine;

public class FallingRoofTrap : MonoBehaviour
{
    public Rigidbody2D roofRb;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Turns gravity back on so the roof drops!
            roofRb.bodyType = RigidbodyType2D.Dynamic;
        }
    }
}