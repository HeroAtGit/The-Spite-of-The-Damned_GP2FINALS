using UnityEngine;

public class SpiritScript : MonoBehaviour
{
    private bool isPlayerNearby = false;

    private void Update()
    {
        // Only interact if the player is standing in the trigger zone AND presses F
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("You interacted with the spirit.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }
}
