using UnityEngine;

public class Scorer : MonoBehaviour
{
    int hits = 0;

    private void OnCollisionEnter(Collision other)
    {
        // Ignore collisions with the floor
        if (other.gameObject.CompareTag("Ground")) return;

        // Count only real obstacles (like spinner or walls)
        if (!other.gameObject.CompareTag("Player"))
        {
            hits++;
            Debug.Log("You've bumped into something! Hits: " + hits);
        }
    }
}

