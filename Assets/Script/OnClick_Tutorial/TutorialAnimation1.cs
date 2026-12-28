using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System;

public class YellowTutorialAnimation : MonoBehaviour
{
    //対象オブジェクトのImageとBoxCollider2Dの取得
    [SerializeField] private Image tutorialUI;
    [SerializeField] private BoxCollider2D boxCollider;

    //対象オブジェクトのアニメーション幅の指定
    [SerializeField] private float TutorialUI_X;
    [SerializeField] private float TutorialUI_Y;

    //アニメーション内の待ち時間の指定
    [SerializeField] private float interval;

    private bool isOpened = false;
    private bool isOpened1 = false;

    public void OnClickTutorialOpenAnimation()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.TutorialSE();
            OpenTutorial().Forget();
        }
    }

    public void OnClickTutorialCloseAnimation()
    {
        if (!isOpened && isOpened1)
        {
            AudioController.Instance.TutorialSE();
            CloseTutorial().Forget();
        }
    }

    public async UniTask OpenTutorial()
    {
        isOpened = true;
        isOpened1 = true;

        //オブジェクトの拡大
        await tutorialUI.rectTransform.DOSizeDelta
            (new Vector2(TutorialUI_X, 2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                boxCollider.size = tutorialUI.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        await UniTask.Delay(TimeSpan.FromSeconds(interval));

        await tutorialUI.rectTransform.DOSizeDelta
            (new Vector2(TutorialUI_X, TutorialUI_Y), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                boxCollider.size = tutorialUI.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
    }

    public async UniTask CloseTutorial()
    {
        isOpened = true;

        //オブジェクトの縮小
        await tutorialUI.rectTransform.DOSizeDelta
            (new Vector2(TutorialUI_X, 2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                boxCollider.size = tutorialUI.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        await tutorialUI.rectTransform.DOSizeDelta
            (new Vector2(0, 2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                boxCollider.size = tutorialUI.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
        isOpened1 = false;
    }
}
