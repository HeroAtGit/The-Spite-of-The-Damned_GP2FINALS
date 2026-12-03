using UnityEngine;

public class AudioScript : MonoBehaviour
{

    [Header("Background Music")]
    [SerializeField] private AudioSource BGM;
    [Header("Menu SFX")]
    [SerializeField] private AudioSource[] audioSFX;

    public void PlayOpenPageSFX()
    {
        if (audioSFX != null)
        {
            audioSFX[0].Play();
        }
    }

    public void PlaySpreadPageSFX()
    {
        if (audioSFX != null)
        {
            audioSFX[1].Play();
        }
    }

    public void PlayClickSFX()
    {
        if (audioSFX != null)
        {
            audioSFX[2].Play();
        }
    }

    public void PlayTypewriterSFX()
    {
        if (audioSFX != null)
        {
            audioSFX[3].Play();
        }
    }
}
