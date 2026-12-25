using UnityEngine;

public class StalkerTrap : MonoBehaviour
{
    public Transform stalkerObject; // The Doom Cube
    public Transform player;        // The Victim
    public float moveSpeed = 3f;    // Keep this slightly slower than the player's run speed
    public float spinSpeed = 200f;  // Visual anxiety

    private bool isHunting = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isHunting)
        {
            isHunting = true;
            
            // Automatically find the player if we forgot to assign it
            if (player == null)
            {
                player = collision.transform;
            }
        }
    }

    void Update()
    {
        if (isHunting && stalkerObject != null && player != null)
        {
            // Relentlessly move the cube towards the player's exact position
            stalkerObject.position = Vector2.MoveTowards(stalkerObject.position, player.position, moveSpeed * Time.deltaTime);
            
            // Spin the cube to make it look extra dangerous
            stalkerObject.Rotate(0, 0, spinSpeed * Time.deltaTime);
        }
    }
}