
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class CreateUI_23 : MonoBehaviour
{
    [SerializeField] private Image createUI_1;
    [SerializeField] private BoxCollider2D createUI_collider_1;
    [SerializeField] private float createUI_1_X_0;
    [SerializeField] private float createUI_1_Y_0;
    [SerializeField] private float createUI_1_X_1;
    [SerializeField] private float createUI_1_Y_1;
    [SerializeField] private float createUI_1_X_2;
    [SerializeField] private float createUI_1_Y_2;

    [SerializeField] private Image createUI_2;
    [SerializeField] private BoxCollider2D createUI_collider_2;
    [SerializeField] private float createUI_2_X_0;
    [SerializeField] private float createUI_2_Y_0;
    [SerializeField] private float createUI_2_X_1;
    [SerializeField] private float createUI_2_Y_1;
    [SerializeField] private float createUI_2_X_2;
    [SerializeField] private float createUI_2_Y_2;

    [SerializeField] private float interval;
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
                (new Vector2(createUI_1_X_1, createUI_1_Y_1), createSpeed_1)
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
                (new Vector2(createUI_1_X_2, createUI_1_Y_2), createSpeed_1)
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
                (new Vector2(createUI_2_X_1, createUI_2_Y_1), createSpeed_2)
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
                (new Vector2(createUI_2_X_2, createUI_2_Y_2), createSpeed_2)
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
            // GameObject”jŠü‚Íˆ—‚ğI—¹
        }
    }

    public async UniTask Close()
    {
        isOpened = true;

        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await createUI_1.rectTransform.DOSizeDelta
                (new Vector2(createUI_1_X_1, createUI_1_Y_1), createSpeed_1)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_1.size = createUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await createUI_1.rectTransform.DOSizeDelta
                (new Vector2(createUI_1_X_0, createUI_1_Y_0), createSpeed_1)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_1.size = createUI_1.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await createUI_2.rectTransform.DOSizeDelta
                (new Vector2(createUI_2_X_1, createUI_2_Y_1), createSpeed_2)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    createUI_collider_2.size = createUI_2.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await createUI_2.rectTransform.DOSizeDelta
                (new Vector2(createUI_2_X_0, createUI_2_Y_0), createSpeed_2)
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
            // GameObject”jŠü‚Íˆ—‚ğI—¹
        }
    }
}
