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

public class SceneScript : MonoBehaviour
{
    [Header("Canvas Groups")]
    [SerializeField] private CanvasGroup FadeScreen;
    [SerializeField] private CanvasGroup BlackBG;
    [SerializeField] private CanvasGroup MiddleManScene;
    [SerializeField] private CanvasGroup ShadesScene;
    [SerializeField] private CanvasGroup DialogueBox;
    [SerializeField] private CanvasGroup StoryPanel;

    private bool isCutsceneActive = true;

    private void Start()
    {
        Time.timeScale = 0f;
        isCutsceneActive = true;

        FadeScreen.alpha = 1f;
        FadeScreen.interactable = true;
        FadeScreen.blocksRaycasts = true;

        BlackBG.alpha = 1f;
        BlackBG.interactable = true;
        BlackBG.blocksRaycasts = true;

        MiddleManScene.alpha = 0f;
        MiddleManScene.interactable = false;
        MiddleManScene.blocksRaycasts = false;

        ShadesScene.alpha = 0f;
        ShadesScene.interactable = false;
        ShadesScene.blocksRaycasts = false;

        DialogueBox.alpha = 0f;
        DialogueBox.interactable = false;
        DialogueBox.blocksRaycasts = false;

        StartCoroutine(PlayCutscene());
    }

    private void Update()
    {
        if (isCutsceneActive && Time.timeScale != 0f)
        {
            Time.timeScale = 0f;
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            SkipCutscene();
            BlackBG.DOFade(0f, 0.2f).SetUpdate(true);
            StoryPanel.DOFade(0f, 0.2f).SetUpdate(true);
        }
    }

    private void SkipCutscene()
    {
        isCutsceneActive = false;
        Time.timeScale = 1f; // Resumes gameplay when skipped

        FadeScreen.alpha = 0f;
        FadeScreen.interactable = false;
        FadeScreen.blocksRaycasts = false;

        MiddleManScene.alpha = 0f;
        MiddleManScene.interactable = false;
        MiddleManScene.blocksRaycasts = false;

        ShadesScene.alpha = 0f;
        ShadesScene.interactable = false;
        ShadesScene.blocksRaycasts = false;

        DialogueBox.alpha = 0f;
        DialogueBox.interactable = false;
        DialogueBox.blocksRaycasts = false;

        BlackBG.interactable = false;
        BlackBG.blocksRaycasts = false;

        StoryPanel.interactable = false;
        StoryPanel.blocksRaycasts = false;

        DOTween.KillAll();
        StopAllCoroutines();
    }


    private IEnumerator PlayCutscene() //NOT DONE!!
    {
        yield return FadeScreen.DOFade(0f, 1f).SetUpdate(true).WaitForCompletion();
        yield return MiddleManScene.DOFade(1f, 1f).SetUpdate(true).WaitForCompletion();
     


    }
}
