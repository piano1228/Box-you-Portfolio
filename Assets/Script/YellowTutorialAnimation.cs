using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class YellowTutorialAnimation : MonoBehaviour
{
    [SerializeField] private Image tutrialUI_01;
    //[SerializeField] private Image tutrialUI_02;
    [SerializeField] private BoxCollider2D collider1;
    //[SerializeField] private BoxCollider2D collider2;
    [SerializeField] private float interval;
    [SerializeField] private float delay;

    private bool isOpened = false;
    private bool isOpened1 = false;

    //[SerializeField] private string nextSceneName;
    [SerializeField] private float originX = 0;
    [SerializeField] private float originY = 2;

    //[SerializeField] private float moveTutorial_X_1;
    //[SerializeField] private float moveTutorial_Y_1;
    //[SerializeField] private float moveTutorial_X_2;
    //[SerializeField] private float moveTutorial_Y_2;

    [SerializeField] private float jumpTutorial_X_1;
    [SerializeField] private float jumpTutorial_Y_1;
    [SerializeField] private float jumpTutorial_X_2;
    [SerializeField] private float jumpTutorial_Y_2;


    /*private void Awake()
    {
        originX = moveSceneImage.rectTransform.sizeDelta.x;
        originY = moveSceneImage.rectTransform.sizeDelta.y;
    }*/

    public void OnClickYellowTutorialOpenAnimation()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.TutorialSE();
            OpenYellowTutorial().Forget();
        }
    }

    public void OnClickYellowTutorialCloseAnimation()
    {
        if (!isOpened && isOpened1)
        {
            AudioController.Instance.TutorialSE();
            CloseYellowTutorial().Forget();
        }
    }

    public async UniTask OpenYellowTutorial()
    {
        isOpened = true;
        isOpened1 = true;

        await tutrialUI_01.rectTransform.DOSizeDelta
            (new Vector2(jumpTutorial_X_1, jumpTutorial_Y_1), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                collider1.size = tutrialUI_01.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        await UniTask.Delay(TimeSpan.FromSeconds(interval));

        await tutrialUI_01.rectTransform.DOSizeDelta
            (new Vector2(jumpTutorial_X_2, jumpTutorial_Y_2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                collider1.size = tutrialUI_01.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
    }

    public async UniTask CloseYellowTutorial()
    {
        isOpened = true;

        await tutrialUI_01.rectTransform.DOSizeDelta
            (new Vector2(jumpTutorial_X_1, jumpTutorial_Y_1), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                collider1.size = tutrialUI_01.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        await tutrialUI_01.rectTransform.DOSizeDelta
            (new Vector2(originX, originY), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                collider1.size = tutrialUI_01.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
        isOpened1 = false;
    }
}
