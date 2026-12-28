using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System;

public class TutorialAnimation : MonoBehaviour
{
    //対象オブジェクト１、２のImageとBoxCollider2Dの取得
    [SerializeField] private Image tutrialUI_1;
    [SerializeField] private Image tutrialUI_2;
    [SerializeField] private BoxCollider2D collider_1;
    [SerializeField] private BoxCollider2D collider_2;

    //アニメーション内の待ち時間の指定
    [SerializeField] private float interval;

    //対象オブジェクト１のアニメーションが終わった後に
    //次の対象オブジェクト２のアニメーションが始まるまでの待ち時間の指定
    [SerializeField] private float delay;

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

        // オブジェクトが破棄されたときにキャンセルするトークン
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            //対象オブジェクト１の拡大
            await tutrialUI_1.rectTransform.DOSizeDelta
                (new Vector2(500, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_1.size = tutrialUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(interval),
                cancellationToken: token
            );

            await tutrialUI_1.rectTransform.DOSizeDelta
                (new Vector2(500, 400), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_1.size = tutrialUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(delay),
                cancellationToken: token
            );

            //対象オブジェクト２の拡大
            await tutrialUI_2.rectTransform.DOSizeDelta
                (new Vector2(350, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_2.size = tutrialUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(interval),
                cancellationToken: token
            );

            await tutrialUI_2.rectTransform.DOSizeDelta
                (new Vector2(350, 400), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_2.size = tutrialUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            isOpened = false;
        }
        catch (OperationCanceledException)
        {
            // オブジェクト破棄時は処理を終了
        }
    }

    public async UniTask CloseTutorial()
    {
        isOpened = true;

        // オブジェクトが破棄されたときにキャンセルするトークン
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            //対象オブジェクト１の縮小
            await tutrialUI_1.rectTransform.DOSizeDelta
                (new Vector2(500, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_1.size = tutrialUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await tutrialUI_1.rectTransform.DOSizeDelta
                (new Vector2(0, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_1.size = tutrialUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            //対象オブジェクトの２縮小
            await tutrialUI_2.rectTransform.DOSizeDelta
                (new Vector2(350, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_2.size = tutrialUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await tutrialUI_2.rectTransform.DOSizeDelta
                (new Vector2(0, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider_2.size = tutrialUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            isOpened = false;
            isOpened1 = false;
        }
        catch (OperationCanceledException)
        {
            // オブジェクト破棄時は処理を終了
        }
    }
}
