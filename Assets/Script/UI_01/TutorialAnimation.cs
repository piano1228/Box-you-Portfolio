using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System;

public class TutorialAnimation : MonoBehaviour
{
    [SerializeField] private Image tutrialUI_01;
    [SerializeField] private Image tutrialUI_02;
    [SerializeField] private BoxCollider2D collider1;
    [SerializeField] private BoxCollider2D collider2;
    [SerializeField] private float interval;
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

        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await tutrialUI_01.rectTransform.DOSizeDelta
                (new Vector2(500, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider1.size = tutrialUI_01.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(interval),
                cancellationToken: token
            );

            await tutrialUI_01.rectTransform.DOSizeDelta
                (new Vector2(500, 400), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider1.size = tutrialUI_01.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(delay),
                cancellationToken: token
            );

            await tutrialUI_02.rectTransform.DOSizeDelta
                (new Vector2(350, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider2.size = tutrialUI_02.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await UniTask.Delay(
                TimeSpan.FromSeconds(interval),
                cancellationToken: token
            );

            await tutrialUI_02.rectTransform.DOSizeDelta
                (new Vector2(350, 400), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider2.size = tutrialUI_02.rectTransform.sizeDelta;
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

    public async UniTask CloseTutorial()
    {
        isOpened = true;

        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await tutrialUI_01.rectTransform.DOSizeDelta
                (new Vector2(500, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider1.size = tutrialUI_01.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await tutrialUI_01.rectTransform.DOSizeDelta
                (new Vector2(0, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider1.size = tutrialUI_01.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await tutrialUI_02.rectTransform.DOSizeDelta
                (new Vector2(350, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider2.size = tutrialUI_02.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            await tutrialUI_02.rectTransform.DOSizeDelta
                (new Vector2(0, 2), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider2.size = tutrialUI_02.rectTransform.sizeDelta;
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
