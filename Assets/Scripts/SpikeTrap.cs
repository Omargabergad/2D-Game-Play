using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    public int trapDamage = 20;
    public float knockbackPower = 1.5f;

    // This runs the exact moment something touches the trap
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object that touched it is the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Try to find the PlayerController script
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();

            if (player != null)
            {
                // Calculate which way to push the player (away from the trap + a little upward)
                Vector2 pushDirection = (collision.transform.position - transform.position).normalized;
                pushDirection.y = 0.5f; // Add a little jump to the knockback

                // Call the exact same TakeDamage function the enemies use!
                player.TakeDamage(trapDamage, pushDirection * knockbackPower);

                Debug.Log("Player stepped on a trap!");
            }
        }
    }
}