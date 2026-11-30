using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GoToGame : MonoBehaviour
{
    public void GoToGameplay(string sceneName)
    {
        /*        menuGroup.DOKill();
                menuGroup.blocksRaycasts = true;

                menuGroup.DOFade(1f, duration)
                    .SetUpdate(true)
                    .OnComplete(() => SceneManager.LoadScene(sceneName));
        */
        SceneManager.LoadScene(sceneName);
    }
}
