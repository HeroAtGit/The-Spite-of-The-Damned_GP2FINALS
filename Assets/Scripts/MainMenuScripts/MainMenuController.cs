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

public class MainMenuController : MonoBehaviour
{
    [Header("Responsive Positions")]
    [SerializeField] RectTransform MainMenuPanel;
    [SerializeField] RectTransform SettingsPanel;
    [SerializeField] RectTransform CreditsPanel;
    [SerializeField] RectTransform StartPanel;
    [SerializeField] RectTransform openTarget;
    [SerializeField] RectTransform[] closedTarget;

    [Header("Canvas Groups")]
    [SerializeField] CanvasGroup Overlay;
    [SerializeField] CanvasGroup BlackScreen;
    [SerializeField] CanvasGroup MainMenuGroup;
    [SerializeField] CanvasGroup SettingsGroup;
    [SerializeField] CanvasGroup CreditsGroup;
    [SerializeField] CanvasGroup StartGroup;
    [SerializeField] CanvasGroup QuitGroup;
    [SerializeField] CanvasGroup TutorialGroup;

    [Header("Timing")]
    [SerializeField] float duration = 0.4f;

    [Header("Audio")]
    [SerializeField] AudioScript audioScript;

    private Sequence currentTween;
    private bool isSettingsOpen;
    private bool isCreditsOpen;
    private bool isQuitOpen = false;

    private bool isTutorialOpen = false;

    private void Awake()
    {
        isSettingsOpen = false;
        isCreditsOpen = false;

        SettingsGroup.alpha = 0;
        SettingsGroup.interactable = false;
        SettingsGroup.blocksRaycasts = false;

        CreditsGroup.alpha = 0;
        CreditsGroup.interactable = false;
        CreditsGroup.blocksRaycasts = false;

        Overlay.alpha = 0;
        Overlay.blocksRaycasts = false;
        Overlay.interactable = false;
        
        BlackScreen.alpha = 1;
        BlackScreen.blocksRaycasts = false;
        BlackScreen.interactable = false;

        QuitGroup.alpha = 0;
        QuitGroup.blocksRaycasts = false;
        QuitGroup.interactable = false;

        StartGroup.alpha = 0;
        StartGroup.blocksRaycasts = false;
        StartGroup.interactable = false;

        TutorialGroup.alpha = 0;
        TutorialGroup.blocksRaycasts = false;
        TutorialGroup.interactable = false;

        currentTween?.Kill();
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(BlackScreen.DOFade(0f, 2f));

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isSettingsOpen)
            {
                CloseSettingsPanel();
                if (audioScript != null) audioScript.PlayOpenPageSFX(); 
            }
            else if (isCreditsOpen)
            {
                CloseCreditsPanel();
                if (audioScript != null) audioScript.PlayOpenPageSFX();
            }
        }

        if (isQuitOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {

            QuitSceneClose();
            if (audioScript != null) audioScript.PlayClickSFX();
        }

        if (isTutorialOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {

            TutorialSceneClose();
            if (audioScript != null) audioScript.PlayClickSFX();
        }
    }

    public void StartGame()
    {
        currentTween?.Kill();
        StartGroup.interactable = false;

        StartPanel.position = openTarget.position;
        StartPanel.localScale = Vector3.one * 1.6f;
        StartPanel.localRotation = Quaternion.Euler(0f, 0f, -6f);
        StartGroup.alpha = 0f;
        Overlay.alpha = 0f;

        BlackScreen.alpha = 0f;
        BlackScreen.blocksRaycasts = true;

        float slamTime = 0.50f;

        currentTween = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        currentTween.Append(Overlay.DOFade(0.95f, slamTime));
        currentTween.Join(StartGroup.DOFade(1f, slamTime * 0.4f));
        currentTween.Join(StartPanel.DOScale(Vector3.one, slamTime).SetEase(Ease.InQuad));
        currentTween.Join(StartPanel.DOLocalRotate(new Vector3(0f, 0f, 1.5f), slamTime).SetEase(Ease.InQuad));

        currentTween.Append(StartPanel.DOShakePosition(0.3f, strength: 22f, vibrato: 35, randomness: 90f, snapping: false, fadeOut: true));
        currentTween.Join(StartPanel.DOShakeRotation(0.3f, strength: new Vector3(0f, 0f, 6f), vibrato: 30));

        currentTween.AppendCallback(() => StartGroup.interactable = true);
        currentTween.AppendInterval(3f);
        currentTween.AppendCallback(() => StartGroup.interactable = false);
        currentTween.Append(BlackScreen.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            SceneManager.LoadScene("GameScene");
        });
    }






    public void OpenSettingsPanel()
    {
        isSettingsOpen = true;
        currentTween?.Kill();

        SettingsPanel.position = closedTarget[0].position;
        SettingsGroup.alpha = 0f;
        Overlay.alpha = 0f;

        SettingsGroup.blocksRaycasts = true;
        SettingsGroup.interactable = false;
        Overlay.blocksRaycasts = true;

        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(Overlay.DOFade(0.9f, duration));
        currentTween.Join(SettingsPanel.DOMove(openTarget.position, duration).SetEase(Ease.OutCubic));
        currentTween.Join(SettingsGroup.DOFade(1f, duration));

        currentTween.OnComplete(() => SettingsGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
        Time.timeScale = 0f;
    }

    public void OpenCreditsPanel()
    {
        isCreditsOpen = true;
        currentTween?.Kill();

        ScrollRect scrollRect = CreditsPanel.GetComponentInChildren<ScrollRect>(true);
        if (scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }

        CreditsPanel.position = closedTarget[1].position;
        CreditsGroup.alpha = 0f;
        Overlay.alpha = 0f;

        CreditsGroup.blocksRaycasts = true;
        CreditsGroup.interactable = false;
        Overlay.blocksRaycasts = true;

        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(Overlay.DOFade(0.9f, duration));
        currentTween.Join(CreditsPanel.DOMove(openTarget.position, duration).SetEase(Ease.OutCubic));
        currentTween.Join(CreditsGroup.DOFade(1f, duration));

        currentTween.OnComplete(() => CreditsGroup.interactable = true);
        currentTween.OnKill(() => currentTween = null);
        Time.timeScale = 0f;
    }

    public void CloseSettingsPanel()
    {
        isSettingsOpen = false;
        currentTween?.Kill();

        SettingsGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(SettingsPanel.DOMove(closedTarget[0].position, duration).SetEase(Ease.InCubic));
        currentTween.Join(SettingsGroup.DOFade(0f, duration));
        currentTween.Join(Overlay.DOFade(0f, duration));

        currentTween.OnComplete(() =>
        {
            SettingsGroup.blocksRaycasts = false;
            Overlay.blocksRaycasts = false;
            Time.timeScale = 1f;
        });
        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseCreditsPanel()
    {
        isCreditsOpen = false;
        currentTween?.Kill();

        CreditsGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(CreditsPanel.DOMove(closedTarget[1].position, duration).SetEase(Ease.InCubic));
        currentTween.Join(CreditsGroup.DOFade(0f, duration));
        currentTween.Join(Overlay.DOFade(0f, duration));

        currentTween.OnComplete(() =>
        {
            CreditsGroup.blocksRaycasts = false;
            Overlay.blocksRaycasts = false;
            Time.timeScale = 1f;
        });
        currentTween.OnKill(() => currentTween = null);
    }

    // QUIT --------------------------------------------
    public void QuitSceneOpen()
    {
        isQuitOpen = true;
        currentTween?.Kill();
        MainMenuGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(Overlay.DOFade(1f, duration));
        currentTween.Join(QuitGroup.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            QuitGroup.blocksRaycasts = true;
            QuitGroup.interactable = true;
        });

        currentTween.OnKill(() => currentTween = null);
    }

    public void QuitSceneClose()
    {
        isQuitOpen = false;
        currentTween?.Kill();

        QuitGroup.blocksRaycasts = false;
        QuitGroup.interactable = false;

        MainMenuGroup.interactable = true;
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(Overlay.DOFade(0f, duration));
        currentTween.Join(QuitGroup.DOFade(0f, duration));
        currentTween.OnKill(() => currentTween = null);
    }
    public void QuitGame()
    {
        currentTween?.Kill();

        QuitGroup.blocksRaycasts = false;
        QuitGroup.interactable = false;
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(BlackScreen.DOFade(1f, duration));
        currentTween.Join(QuitGroup.DOFade(0f, duration));
        currentTween.OnComplete(() =>
        {
            Application.Quit();
            Debug.Log("Game is exiting");
        });
        currentTween.OnKill(() => currentTween = null);
    }

    // TUTORIAL --------------------------------------------

    public void TutorialSceneOpen()
    {
        isTutorialOpen = true;
        currentTween?.Kill();
        MainMenuGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(Overlay.DOFade(1f, duration));
        currentTween.Join(TutorialGroup.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            TutorialGroup.blocksRaycasts = true;
            TutorialGroup.interactable = true;
        });

        currentTween.OnKill(() => currentTween = null);
    }

    public void TutorialSceneClose()
    {
        isTutorialOpen = false;
        currentTween?.Kill();

        TutorialGroup.blocksRaycasts = false;
        TutorialGroup.interactable = false;

        MainMenuGroup.interactable = true;
        currentTween = DOTween.Sequence().SetUpdate(true);
        currentTween.Append(Overlay.DOFade(0f, duration));
        currentTween.Join(TutorialGroup.DOFade(0f, duration));
        currentTween.OnKill(() => currentTween = null);
    }
    public void GoToTutorialGame()
    {
        currentTween?.Kill();

        QuitGroup.blocksRaycasts = false;

        QuitGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(TutorialGroup.DOFade(0f, duration));

        currentTween.Join(BlackScreen.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            SceneManager.LoadScene("TutorialScene");
        });
        currentTween.OnKill(() => currentTween = null);
    }
}
