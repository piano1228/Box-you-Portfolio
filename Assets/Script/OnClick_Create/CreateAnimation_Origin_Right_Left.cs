using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class CreateAnimation_Origin_Right_Left : MonoBehaviour
{
    //対象オブジェクトのImageとBoxCollider2Dの取得
    [SerializeField] private Image createImage;
    [SerializeField] private BoxCollider2D boxCollider;

    //オブジェクトの伸び幅の指定
    [SerializeField] private float limit_X;
    [SerializeField] private float limit_Y;

    //縮小の動作まで行うかの指定
    [SerializeField] private bool reverse;

    //縮小までの時間の指定
    [SerializeField] private float interval;

    private bool isOpened = false;
    private bool isOpened1 = false;

    public void OnClickCreateOriginRight()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.CreateSE();
            CreateOriginRight().Forget();
        }
    }

    public void OnClickCreateOriginLeft()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.CreateSE();
            CreateOriginLeft().Forget();
        }
    }

    public void OnClickCloseOriginRight()
    {
        if (!isOpened && isOpened1)
        {
            AudioController.Instance.CreateSE();
            CloseOriginRight().Forget();
        }
    }

    public void OnClickCloseOriginLeft()
    {
        if (!isOpened && isOpened1)
        {
            AudioController.Instance.CreateSE();
            CloseOriginLeft().Forget();
        }
    }

    public async UniTask CreateOriginRight()
    {
        isOpened = true;
        isOpened1 = true;

        // オブジェクトが破棄されたときにキャンセルするトークン
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await createImage.rectTransform.DOSizeDelta
                (new Vector2(limit_X, limit_Y), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    Rect rect = createImage.rectTransform.rect;

                    boxCollider.size = rect.size;
                    boxCollider.offset = new Vector2(-rect.width / 2f, 0f);
                })
                .Play()
                .AsyncWaitForCompletion();

            if (reverse)
            {
                await UniTask.Delay(
                    TimeSpan.FromSeconds(interval),
                    cancellationToken: token
                );

                await createImage.rectTransform.DOSizeDelta
                    (new Vector2(0, 4), 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        Rect rect = createImage.rectTransform.rect;

                        boxCollider.size = rect.size;
                        boxCollider.offset = new Vector2(-rect.width / 2f, 0f);
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                isOpened1 = false;
            }
            isOpened = false;
        }
        catch (OperationCanceledException)
        {
            // オブジェクト破棄時は処理を終了
        }
    }
    
    public async UniTask CreateOriginLeft()
    {
        isOpened = true;
        isOpened1 = true;

        // オブジェクトが破棄されたときにキャンセルするトークン
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await createImage.rectTransform.DOSizeDelta
                (new Vector2(limit_X, limit_Y), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    Rect rect = createImage.rectTransform.rect;

                    boxCollider.size = rect.size;
                    boxCollider.offset = new Vector2(rect.width / 2f, 0f);
                })
                .Play()
                .AsyncWaitForCompletion();

            if (reverse)
            {
                await UniTask.Delay(
                    TimeSpan.FromSeconds(interval),
                    cancellationToken: token
                );

                await createImage.rectTransform.DOSizeDelta
                    (new Vector2(0, 4), 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        Rect rect = createImage.rectTransform.rect;

                        boxCollider.size = rect.size;
                        boxCollider.offset = new Vector2(rect.width / 2f, 0f);
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                isOpened1 = false;
            }
            isOpened = false;
        }
        catch (OperationCanceledException)
        {
            // GameObject破棄時は処理を終了
        }
    }

    public async UniTask CloseOriginRight()
    {
        isOpened = true;

        await createImage.rectTransform.DOSizeDelta
            (new Vector2(0, 4), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                boxCollider.size = rect.size;
                boxCollider.offset = new Vector2(rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
        isOpened1 = false;
    }

    public async UniTask CloseOriginLeft()
    {
        isOpened = true;

        await createImage.rectTransform.DOSizeDelta
            (new Vector2(0, 4), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                boxCollider.size = rect.size;
                boxCollider.offset = new Vector2(-rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
        isOpened1 = false;
    }
}
