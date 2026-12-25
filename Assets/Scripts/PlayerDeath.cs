using UnityEngine;
using UnityEngine.SceneManagement; // This line is crucial for reloading levels!

public class PlayerDeath : MonoBehaviour
{
    // This built-in Unity function listens for "Is Trigger" collisions
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // We check if the object we just touched has the "Trap" tag
        if (collision.gameObject.CompareTag("Trap"))
        {
            // If it is a trap, instantly reload the current level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}