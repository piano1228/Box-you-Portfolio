using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;
public class CreateUI_23 : MonoBehaviour
{
    //対象オブジェクト１のImageとBoxCollider2Dの取得
    [SerializeField] private Image createUI_1;
    [SerializeField] private BoxCollider2D createUI_collider_1;

    //対象オブジェクト１のアニメーション幅の指定
    [SerializeField] private float createUI_1_X;
    [SerializeField] private float createUI_1_Y;

    //対象オブジェクト２のImageとBoxCollider2Dの取得
    [SerializeField] private Image createUI_2;
    [SerializeField] private BoxCollider2D createUI_collider_2;

    //対象オブジェクト２のアニメーション幅の指定
    [SerializeField] private float createUI_2_X;
    [SerializeField] private float createUI_2_Y;

    //アニメーション内の待ち時間の指定
    [SerializeField] private float interval;

    //対象オブジェクト１のアニメーションが終わった後に
    //次の対象オブジェクト２のアニメーションが始まるまでの待ち時間の指定
    [SerializeField] private float delay;

    [SerializeField] private float createSpeed_1;
    [SerializeField] private float createSpeed_2;
    private bool isOpened = false;
    private bool isOpened1 = false;

    public void OnClickCreate()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.CreateSE();
            Create().Forget();
        }
    }

    public void OnClickClose()
    {
        if (!isOpened && isOpened1)
        {
            AudioController.Instance.CreateSE();
            Close().Forget();
        }
    }

    public async UniTask Create()
    {
        isOpened = true;
        isOpened1 = true;

        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await createUI_1.rectTransform.DOSizeDelta
                (new Vector2(createUI_1_X, 4), createSpeed_1)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_1.size = createUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(interval),
                cancellationToken: token
            );

            await createUI_1.rectTransform.DOSizeDelta
                (new Vector2(createUI_1_X, createUI_1_Y), createSpeed_1)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_1.size = createUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(delay),
                cancellationToken: token
            );

            await createUI_2.rectTransform.DOSizeDelta
                (new Vector2(createUI_2_X, 4), createSpeed_2)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_2.size = createUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(interval),
                cancellationToken: token
            );

            await createUI_2.rectTransform.DOSizeDelta
                (new Vector2(createUI_2_X, createUI_2_Y), createSpeed_2)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_2.size = createUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            isOpened = false;
        }
        catch (OperationCanceledException)
        {
            // GameObject破棄時は処理を終了
        }
    }

    public async UniTask Close()
    {
        isOpened = true;

        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await createUI_1.rectTransform.DOSizeDelta
                (new Vector2(createUI_1_X, 4), createSpeed_1)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_1.size = createUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await createUI_1.rectTransform.DOSizeDelta
                (new Vector2(0, 4), createSpeed_1)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_1.size = createUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await createUI_2.rectTransform.DOSizeDelta
                (new Vector2(createUI_2_X, 4), createSpeed_2)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_2.size = createUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await createUI_2.rectTransform.DOSizeDelta
                (new Vector2(0, 4), createSpeed_2)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_2.size = createUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            isOpened = false;
            isOpened1 = false;
        }
        catch (OperationCanceledException)
        {
            // GameObject破棄時は処理を終了
        }
    }
}
