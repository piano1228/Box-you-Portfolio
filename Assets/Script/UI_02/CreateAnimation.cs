using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class CreateAnimation : MonoBehaviour
{
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D collider;

    private bool isOpend=false;
    [SerializeField] private bool reverse;  //k¬‚Ì“®ì‚Ü‚Ås‚¤‚©‚Ç‚¤‚©‚Ìbool

    [SerializeField] private float x = 0;
    [SerializeField] private float y = 0;

    [SerializeField] private float interval = 0;


    public void OnClickCreateAnimation()
    {
        if (isOpend == false)
        {
            AudioController.Instance.CreateSE();
            Create().Forget();
        }
    }

    public async UniTask Create()
    {

        isOpend = true;

        await scaffold.rectTransform.DOSizeDelta
            (new Vector2(x, y), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                collider.size = scaffold.rectTransform.sizeDelta;
            })
            .Play()
            .AsyncWaitForCompletion();

        if (reverse == true)
        {

            await UniTask.Delay(TimeSpan.FromSeconds(interval));

            await scaffold.rectTransform.DOSizeDelta
                (new Vector2(0, 4), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider.size = scaffold.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            isOpend = false;
        }

    }

}
