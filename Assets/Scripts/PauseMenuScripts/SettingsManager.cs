using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class SettingsManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup settingsGroup;

    [Header("Timing")]
    [SerializeField] private float duration = 0.4f;

    private Sequence currentTween;
    private bool isOpen;

    private void Awake()
    {
        settingsGroup.alpha = 0f;
        settingsGroup.blocksRaycasts = false;
        settingsGroup.interactable = false;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isOpen)
                CloseSettings();
        }
    }

    public void OpenSettings()
    {
        isOpen = true;

        currentTween?.Kill();

        settingsGroup.alpha = 0f;
        settingsGroup.blocksRaycasts = true;
        settingsGroup.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(settingsGroup.DOFade(1f, duration));

        currentTween.OnComplete(() => settingsGroup.interactable = true);

        currentTween.OnKill(() => currentTween = null);
    }

    public void CloseSettings()
    {
        isOpen = true;

        currentTween?.Kill();

        currentTween = DOTween.Sequence().SetUpdate(true);

        settingsGroup.interactable = false;

        currentTween.Join(settingsGroup.DOFade(0, duration));

        currentTween.OnComplete(() =>
        {
            settingsGroup.interactable = false;
            settingsGroup.blocksRaycasts = false;
        });

        currentTween.OnKill(() => currentTween = null);
    }
}
