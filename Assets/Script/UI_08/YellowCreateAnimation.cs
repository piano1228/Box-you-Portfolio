using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class YellowCreateAnimation : MonoBehaviour
{
    [SerializeField] private Image createImage;
    [SerializeField] private BoxCollider2D collider;

    private bool isOpened = false;
    private bool isOpened1 = false;


    [SerializeField] private float create_X_1;
    [SerializeField] private float create_Y_1;
    [SerializeField] private float create_X_2;
    [SerializeField] private float create_Y_2;

    [SerializeField] private float interval;
    [SerializeField] private bool isLimited;
    public void OnClickOpenOriginLeft()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.CreateSE();
            OpenOriginLeft().Forget();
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


    public void OnClickOpenOriginRight()
    {
        if (!isOpened && !isOpened1)
        {
            AudioController.Instance.CreateSE();
            OpenOriginRight().Forget();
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



    public async UniTask OpenOriginLeft()
    {
        isOpened = true;
        isOpened1 = true;

        await createImage.rectTransform.DOSizeDelta
            (new Vector2(create_X_1, create_Y_1), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                collider.size = rect.size;
                collider.offset = new Vector2(rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

        if (isLimited)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(interval));

            await createImage.rectTransform.DOSizeDelta
            (new Vector2(create_X_2, create_Y_2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                collider.size = rect.size;
                collider.offset = new Vector2(rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

            isOpened = false;
            isOpened1 = false;
        }

        isOpened = false;
    }

    public async UniTask CloseOriginRight()
    {
        isOpened = true;

        await createImage.rectTransform.DOSizeDelta
            (new Vector2(create_X_2, create_Y_2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                collider.size = rect.size;
                collider.offset = new Vector2(rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
        isOpened1 = false;
    }

    public async UniTask OpenOriginRight()
    {
        isOpened = true;
        isOpened1 = true;

        await createImage.rectTransform.DOSizeDelta
            (new Vector2(create_X_1, create_Y_1), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                collider.size = rect.size;
                collider.offset = new Vector2(-rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

        if (isLimited)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(interval));

            await createImage.rectTransform.DOSizeDelta
            (new Vector2(create_X_2, create_Y_2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                collider.size = rect.size;
                collider.offset = new Vector2(-rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

            isOpened = false;
            isOpened1 = false;
        }
        isOpened = false;
    }

    public async UniTask CloseOriginLeft()
    {
        isOpened = true;

        await createImage.rectTransform.DOSizeDelta
            (new Vector2(create_X_2, create_Y_2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                Rect rect = createImage.rectTransform.rect;

                collider.size = rect.size;
                collider.offset = new Vector2(-rect.width / 2f, 0f);
            })
            .Play()
            .AsyncWaitForCompletion();

        isOpened = false;
        isOpened1 = false;
    }





}
