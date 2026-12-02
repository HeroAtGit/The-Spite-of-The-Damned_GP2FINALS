using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReplayTutorial : MonoBehaviour
{
    [Header("CanvasGroup")]
    [SerializeField] CanvasGroup gameOverPanel;

    private Sequence currentTween;

    public void GoToTutorialGame()
    {
        currentTween?.Kill();

        gameOverPanel.blocksRaycasts = false;

        gameOverPanel.interactable = false;

        currentTween = DOTween.Sequence().SetUpdate(true);

        currentTween.Join(gameOverPanel.DOFade(0f, 1f));

/*        currentTween.Join(BlackScreen.DOFade(1f, duration));*/

        currentTween.OnComplete(() =>
        {
            SceneManager.LoadScene("TutorialScene");
        });
        currentTween.OnKill(() => currentTween = null);
    }
}
