using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.SceneManagement;

public class SkipTutorial : MonoBehaviour
{

    [Header("CanvasGroups")]
    [SerializeField] CanvasGroup BlackScreen;
    [SerializeField] CanvasGroup DialogueBox;

    [Header("Timing")]
    [SerializeField] float duration = 0.4f;
    private Sequence currentTween;

    private void Awake()
    {
        BlackScreen.alpha = 0;
        BlackScreen.blocksRaycasts = false;
        BlackScreen.interactable = false;

        DialogueBox.alpha = 1;
        DialogueBox.interactable = true;
        DialogueBox.blocksRaycasts = true;
    }
    public void EndTutorial()
    {
        currentTween?.Kill();

        DialogueBox.blocksRaycasts = false;

        DialogueBox.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(DialogueBox.DOFade(0f, duration));

        currentTween.Join(BlackScreen.DOFade(1f, duration));

        currentTween.OnComplete(() => SceneManager.LoadScene("Main Menu"));

        currentTween.OnKill(() => currentTween = null);
    }
}
