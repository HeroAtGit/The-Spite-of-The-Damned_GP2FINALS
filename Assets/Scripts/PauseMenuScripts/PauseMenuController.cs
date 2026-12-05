using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class PauseMenuController : MonoBehaviour
{

    [Header("Responsive Positions")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private RectTransform openTarget;
    [SerializeField] private RectTransform closedTarget;

    [Header("Canvas Groups")]
    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private CanvasGroup settingsGroup;
    [SerializeField] private CanvasGroup[] buttonGroups;

    [Header("Animated Controls")]
    [SerializeField] private Transform[] buttonTransforms;

    [Header("Timing")]
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private float stagger = 0.08f;

    [Header("Audio")]
    [SerializeField] AudioScript audioScript;

    [Header("Dependencies")]
    [SerializeField] private DialogueMover dialogueMover;

    private Sequence currentTween;
    private bool isOpen;
    private bool settingsOpen;

    public bool isPaused;

    private void Awake()
    {
        panel.position = closedTarget.position;
        overlay.alpha = 0f;
        overlay.blocksRaycasts = false;
        menuGroup.alpha = 0f;
        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = false;
        settingsGroup.alpha = 0f;
        settingsGroup.blocksRaycasts = false;
        settingsGroup.interactable = false;
        PrepareButtons();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (settingsOpen)
            {
                CloseSettings();
                if (audioScript != null) audioScript.PlayOpenPageSFX();
            }
            else if (isOpen)
            { 
                ClosePauseMenu();
                if (audioScript != null) audioScript.PlayOpenPageSFX();
            }
            else
                OpenPauseMenu();
                if (audioScript != null) audioScript.PlayOpenPageSFX();
        }
    }

    public void OpenPauseMenu()
    {
        isOpen = true;
        isPaused = true;

        currentTween?.Kill();

        PrepareButtons();

        panel.position = closedTarget.position;
        overlay.alpha = 0f;
        menuGroup.alpha = 0f;
        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = true;
        overlay.blocksRaycasts = true;
        Time.timeScale = 0f;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(overlay.DOFade(0.72f, 0.25f));

        currentTween.Join(panel.DOMove(openTarget.position, duration).SetEase(Ease.OutCubic));

        currentTween.Join(menuGroup.DOFade(1f, duration));

        currentTween.Insert(0.18f, CreateButtonIntro());

        currentTween.OnComplete(() => menuGroup.interactable = true);

        currentTween.OnKill(() => currentTween = null);
    }

    public void OpenSettings()
    {
        settingsOpen = true;

        currentTween?.Kill();

        settingsGroup.alpha = 0f;
        settingsGroup.blocksRaycasts = true;
        settingsGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(menuGroup.DOFade(0.5f, duration));

        currentTween.Join(settingsGroup.DOFade(1f, duration));

        currentTween.OnComplete(() => settingsGroup.interactable = true);

        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseSettings()
    {
        settingsOpen = false;

        currentTween?.Kill();

        settingsGroup.interactable = false;
        settingsGroup.blocksRaycasts = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(settingsGroup.DOFade(0f, duration));

        currentTween.Append(menuGroup.DOFade(1f, duration));

        currentTween.OnComplete(() => menuGroup.interactable = true);

        currentTween.OnKill(() => currentTween = null);
    }
    public void ClosePauseMenu()
    {
        isOpen = false;
        isPaused = false;
        currentTween?.Kill();

        menuGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Append(panel.DOMove(closedTarget.position, duration).SetEase(Ease.InCubic));

        currentTween.Join(menuGroup.DOFade(0f, duration));

        currentTween.Join(overlay.DOFade(0f, duration));

        currentTween.OnComplete(() =>
        {
            menuGroup.blocksRaycasts = false;
            overlay.blocksRaycasts = false;
        });

        if (dialogueMover == null || !dialogueMover.gameObject.activeInHierarchy)
        {
            Time.timeScale = 1f;
        }

        currentTween.OnKill(() => currentTween = null);
    }

    public void GoToMain()
    {
        currentTween?.Kill();
        menuGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(menuGroup.DOFade(0f, duration));

        currentTween.Join(panel.DOScale(0f, duration));

        currentTween.Join(overlay.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            SceneManager.LoadScene("Main Menu");
        });
    }
    private Sequence CreateButtonIntro()
    {
        Sequence buttons = DOTween.Sequence();

        for (int i = 0; i < buttonTransforms.Length; i++)
        {
            float time = i * stagger;

            buttons.Insert(time,
                buttonTransforms[i]
                .DOScale(0.2f, 0.2f)
                .SetEase(Ease.OutBack));

            buttons.Insert(time, buttonGroups[i].DOFade(1f, 0.2f));
        }

        return buttons;
    }

    private void PrepareButtons()
    {
        for (int i = 0; i < buttonTransforms.Length; i++)
        {
            buttonTransforms[i].localScale = Vector3.one * 0.85f;
            buttonGroups[i].alpha = 0f;
        }
    }

    public void GoToSanctuary()
    {
        currentTween?.Kill();
        menuGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(menuGroup.DOFade(0f, duration));

        currentTween.Join(panel.DOScale(0f, duration));

        currentTween.Join(overlay.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Sanctuary Room");
        });
    }
    public void GoToLv2()
    {
        currentTween?.Kill();
        menuGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(menuGroup.DOFade(0f, duration));

        currentTween.Join(panel.DOScale(0f, duration));

        currentTween.Join(overlay.DOFade(1f, duration));

        currentTween.OnComplete(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("GameSceneLv2");
        });
        
    }
}
