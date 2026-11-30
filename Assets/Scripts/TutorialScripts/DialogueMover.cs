using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
public class DialogueMover : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public TextMeshProUGUI dialogueCount;
    public string[] lines;
    public string[] numberDialogue;
    public float textSpeed;
    private int lineIndex;
    private int countIndex;

/*    private void Awake()
    {
        Time.timeScale = 0;
    }*/

    private void Update()
    {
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
        textComponent.text = string.Empty;
        dialogueCount.text = string.Empty;
        StartDialogue();
        StartCount();
    }
    void StartDialogue()
    {
        lineIndex = 0;
        StartCoroutine(TypeLine());
    }

    void StartCount()
    {
        countIndex = 0;
        StartCoroutine(ShowNumber());
    }

    IEnumerator TypeLine()
    {
        foreach(char c in lines[lineIndex].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    IEnumerator ShowNumber()
    {
        foreach (char d in numberDialogue[countIndex].ToCharArray())
        {
            dialogueCount.text += d;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    public void NextLine()
    {
        if (lineIndex < lines.Length - 1)
        {
            StopAllCoroutines();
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
            textComponent.text = lines[lineIndex];
            dialogueCount.text = numberDialogue[countIndex];
            return;
        }

        NextLine();
        NextLineNumber();
    }

    public void PreviousLine()
    {
        /*        if (lineIndex < lines.Length + 1)
                {
                    lineIndex--;
                    textComponent.text = string.Empty;
                    StartCoroutine(TypeLine());
                }
                else
                {
                    gameObject.SetActive(false);
                }*/
        if (lineIndex > 0)
        {
            StopAllCoroutines();
            lineIndex--;
            countIndex--;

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
}
