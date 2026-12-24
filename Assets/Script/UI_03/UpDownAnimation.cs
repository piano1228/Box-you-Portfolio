using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;


public class UpDownAnimation : MonoBehaviour
{
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D boxCollider;

    private bool isOpendUp = false;
    private bool isOpendDown = false;

    [SerializeField] private bool reverseUp;  //k¬‚Ì“®ì‚Ü‚Ås‚¤‚©‚Ç‚¤‚©‚Ìbool
    [SerializeField] private bool reverseDown;
    [SerializeField] private bool upperLimit;
    [SerializeField] private bool lowerLimit;

    [SerializeField] private int upperLimitIndex;
    [SerializeField] private int lowerLimitIndex;

    [SerializeField] private int upperI;
    [SerializeField] private int lowerI;

    [SerializeField] private float x = 0;
    [SerializeField] private float y = 0;
    //[SerializeField] private float addX = 0;
    [SerializeField] private float addY = 0;

    [SerializeField] private float interval = 0;

    public void OnClickUpAnimation()
    {
        if (isOpendUp == false)
        {
            AudioController.Instance.UpSE();
            Up().Forget();
        }
    }

    public void OnClickDownAnimation()
    {
        if (isOpendDown == false)
        {
            AudioController.Instance.DownSE();
            Down().Forget();
        }
    }


    public async UniTask Up()
    {
        if (upperLimit)
        {
            if (upperLimitIndex > upperI)
            {
                isOpendUp = true;

                y += addY;
                upperI++;
                lowerI--;

                await scaffold.rectTransform.DOAnchorPos
                    (new Vector2(x, y),0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        boxCollider.size = scaffold.rectTransform.sizeDelta;
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                if (reverseUp == true)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(interval));

                    y -= addY;
                    upperI--;
                    lowerI++;

                    await scaffold.rectTransform.DOAnchorPos
                        (new Vector2(x, y), 0.5f)
                        .SetEase(Ease.OutCubic)
                        .SetLink(gameObject)
                        .OnUpdate(() =>
                        {
                            boxCollider.size = scaffold.rectTransform.sizeDelta;
                        })
                        .Play()
                        .AsyncWaitForCompletion();

                    isOpendUp = false;
                }
                isOpendUp = false;
            }
        }
        else
        {
            isOpendUp = true;

            y += addY;

            await scaffold.rectTransform.DOAnchorPos
                (new Vector2(x, y), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    boxCollider.size = scaffold.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            if (reverseUp == true)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(interval));

                y -= addY;

                await scaffold.rectTransform.DOAnchorPos
                    (new Vector2(x, y), 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        boxCollider.size = scaffold.rectTransform.sizeDelta;
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                isOpendUp = false;
            }
            isOpendUp = false;
        }
    }


    public async UniTask Down()
    {

        if (lowerLimit)
        {
            if (lowerLimitIndex > lowerI)
            {
                isOpendDown = true;

                y -= addY;
                lowerI++;
                upperI--;

                await scaffold.rectTransform.DOAnchorPos
                    (new Vector2(x, y), 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        boxCollider.size = scaffold.rectTransform.sizeDelta;
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                if (reverseDown == true)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(interval));

                    y += addY;
                    lowerI--;
                    upperI++;

                    await scaffold.rectTransform.DOAnchorPos
                        (new Vector2(x, y), 0.5f)
                        .SetEase(Ease.OutCubic)
                        .SetLink(gameObject)
                        .OnUpdate(() =>
                        {
                            boxCollider.size = scaffold.rectTransform.sizeDelta;
                        })
                        .Play()
                        .AsyncWaitForCompletion();

                    isOpendDown = false;
                }
                isOpendDown = false;
            }
        }
        else
        {
            isOpendDown = true;

            y -= addY;

            await scaffold.rectTransform.DOAnchorPos
                (new Vector2(x, y), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    boxCollider.size = scaffold.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            if (reverseDown == true)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(interval));

                y += addY;

                await scaffold.rectTransform.DOAnchorPos
                    (new Vector2(x, y), 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        boxCollider.size = scaffold.rectTransform.sizeDelta;
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                isOpendDown = false;
            }
            isOpendDown = false;
        }
    }
}
