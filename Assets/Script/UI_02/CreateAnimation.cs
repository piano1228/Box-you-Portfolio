using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System;

public class CreateAnimation : MonoBehaviour
{
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D boxCollider;

    private bool isOpend=false;
    [SerializeField] private bool reverse;  //縮小の動作まで行うかどうかのbool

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

        // GameObjectが破棄されたときにキャンセルするトークン
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await scaffold.rectTransform.DOSizeDelta
                (new Vector2(x, y), 0.5f)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    boxCollider.size = scaffold.rectTransform.sizeDelta;
                })
                .Play()
                .AsyncWaitForCompletion();

            if (reverse == true)
            {
                // GameObjectが破棄されたらキャンセル
                await UniTask.Delay(
                    TimeSpan.FromSeconds(interval),
                    cancellationToken: token
                );

                await scaffold.rectTransform.DOSizeDelta
                    (new Vector2(0, 4), 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetLink(gameObject)
                    .OnUpdate(() =>
                    {
                        boxCollider.size = scaffold.rectTransform.sizeDelta;
                    })
                    .Play()
                    .AsyncWaitForCompletion();

                isOpend = false;
            }
        }
        catch (OperationCanceledException)
        {
            // GameObject破棄によるキャンセル時は何もしない
        }
    }

}
