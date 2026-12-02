using DG.Tweening;
using Sirenix.OdinInspector;
using System.Collections;
using TMPro;
/*using Unity.VisualScripting;*/
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class DialogueMover : MonoBehaviour
{
    [Header("Canvas Groups")]
    [SerializeField] CanvasGroup dialogueBox;
    [Header("Texts")]
    public TextMeshProUGUI textComponent;
    public TextMeshProUGUI dialogueCount;

    [Header("Dialogues")]
    public string[] lines;
    public string[] numberDialogue;

    [Header("Speed")]
    public float textSpeed;
    private int lineIndex;
    private int countIndex;

    [Header("Audio")]
    [SerializeField] AudioSource typewriteSFX;

    [Header("Dependencies")]
    [SerializeField] private PauseMenuController pauseMenu;

    private Sequence currentTween;

    private void OnEnable()
    {
        dialogueBox.alpha = 1f;
        Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        if (pauseMenu == null || !pauseMenu.isPaused)
        {
            Time.timeScale = 1f;
        }
        StopSFX();
    }

    private void Update()
    {
        if (pauseMenu != null && pauseMenu.isPaused) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (textComponent.text == lines[lineIndex] && dialogueCount.text == numberDialogue[countIndex])
            {
                NextLine();
                NextLineNumber();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[lineIndex];
                dialogueCount.text = numberDialogue[countIndex];
            }
        }
    }
    private void Start()
    {
        Time.timeScale = 0f;
        textComponent.text = string.Empty;
        dialogueCount.text = string.Empty;
        StartDialogue();
        StartCount();
    }
    void StartDialogue()
    {
        lineIndex = 0;
        StartCoroutine(TypeLine());
/*        StartCoroutine(PlayTypewriter());*/
    }

    void StartCount()
    {
        countIndex = 0;
        StartCoroutine(ShowNumber());
    }

    IEnumerator TypeLine()
    {
        if (typewriteSFX != null && !typewriteSFX.isPlaying)
        {
            typewriteSFX.Play();
        }
        foreach (char c in lines[lineIndex].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSecondsRealtime(textSpeed);
        }

        StopSFX();
    }

    IEnumerator ShowNumber()
    {
        foreach (char d in numberDialogue[countIndex].ToCharArray())
        {
            dialogueCount.text += d;
            yield return new WaitForSecondsRealtime(textSpeed);
        }
    }

    public void NextLine()
    {
        if (lineIndex < lines.Length - 1)
        {
            StopAllCoroutines();
            StopSFX();
            lineIndex++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void ComboOfNextLineandNextLineNumber()
    {
        if (textComponent.text != lines[lineIndex] || dialogueCount.text != numberDialogue[countIndex])
        {
            StopAllCoroutines();
            StopSFX();
            textComponent.text = lines[lineIndex];
            dialogueCount.text = numberDialogue[countIndex];
            return;
        }

        NextLine();
        NextLineNumber();
    }

    public void PreviousLine()
    {
        if (lineIndex > 0)
        {
            StopAllCoroutines();
            lineIndex--;
            countIndex--;
            StopSFX();
            textComponent.text = string.Empty;
            dialogueCount.text = string.Empty;

            StartCoroutine(TypeLine());
            StartCoroutine(ShowNumber());
        }
    }
    void NextLineNumber()
    {
        if (countIndex < numberDialogue.Length - 1)
        {
            countIndex++;
            dialogueCount.text = string.Empty;
            StartCoroutine(ShowNumber());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void DestroyTutorialBox(GameObject tutorialGuide)
    {
        dialogueBox.interactable = false;
        dialogueBox.blocksRaycasts = false;

        currentTween?.Kill();
        StopAllCoroutines();
        StopSFX();
        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(dialogueBox.DOFade(0f, 1f));

        currentTween.OnComplete(() => Destroy(tutorialGuide));

        currentTween.OnKill(() => currentTween = null);
/*        if (tutorialGuide != null)
        {
            Destroy(tutorialGuide);
        }*/
    }
    private void StopSFX()
    {
        if (typewriteSFX != null && typewriteSFX.isPlaying)
        {
            typewriteSFX.Stop();
        }
    }
}
