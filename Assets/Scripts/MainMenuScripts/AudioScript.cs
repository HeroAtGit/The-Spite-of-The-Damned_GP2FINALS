using UnityEngine;

public class AudioScript : MonoBehaviour
{
    [Header("Menu SFX")]
    [SerializeField] private AudioSource OpenPage;
    [SerializeField] private AudioSource SpreadPage;

    public void PlayOpenPageSFX()
    {
        if (OpenPage != null)
        {
            OpenPage.Play();
        }
    }

    public void PlaySpreadPageSFX()
    {
        if (SpreadPage != null)
        {
            SpreadPage.Play();
        }
    }
}
