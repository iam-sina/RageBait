using UnityEngine;

public class UpsideDownSpikeTrigger : MonoBehaviour
{
    public UpsideDownSpike connectedTrap; // Drag your CeilingSpikes into this slot in the Inspector!

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            connectedTrap.SpringTrap();
        }
    }
}