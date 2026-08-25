using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class LoopAnimation : MonoBehaviour
{
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D collider;

    private bool isOpend = false;
    private bool isPaused = false;

  //  [SerializeField] private bool reverse;  //k¬‚Ì“®ì‚Ü‚Ås‚¤‚©‚Ç‚¤‚©‚Ìbool

    [SerializeField] private float before_X = 0;
    [SerializeField] private float before_Y = 0;
    [SerializeField] private float after_X = 0;
    [SerializeField] private float after_Y = 0;


    [SerializeField] private float animationSpeed;
   // [SerializeField] private float interval = 0;


    public void OnClickPlayAnimation()
    {
        if (isOpend == false)
        {
            isPaused = false;
            AnimationPlay().Forget();
        }
    }

    public void OnClickPauseAnimation()
    {
        if (isOpend == true)
        {
            isOpend = false;
            isPaused = true;
        }

    }


    public async UniTask AnimationPlay()
    {
        isOpend = true;

        while (true)
        { 
            await scaffold.rectTransform.DOSizeDelta
                (new Vector2(before_X, before_Y), animationSpeed)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider.size = scaffold.rectTransform.sizeDelta;
                })
                .Play();

            Tweener tweener = scaffold.rectTransform.DOSizeDelta(new Vector2(before_X, before_Y), animationSpeed);

            if (isPaused)
            {
                tweener.Pause().Forget();
            }

            await scaffold.rectTransform.DOSizeDelta
                (new Vector2(after_X, after_Y), animationSpeed)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider.size = scaffold.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            Tweener tweener1 = scaffold.rectTransform.DOSizeDelta(new Vector2(after_X, after_Y), animationSpeed);

            if (isPaused)
            {
                tweener1.Pause();
            }
        }
    }
}


