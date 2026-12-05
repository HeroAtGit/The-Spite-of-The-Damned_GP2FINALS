using UnityEngine;
using UnityEngine.SceneManagement;

public class SpiritScript : MonoBehaviour
{
    private bool isPlayerNearby = false;

    private void Update()
    {
        // Only interact if the player is standing in the trigger zone AND presses F
        if (isPlayerNearby == true)
        {
            SceneManager.LoadScene("GameSceneLv2");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }
}
