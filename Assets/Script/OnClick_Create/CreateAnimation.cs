using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System;
public class CreateAnimation : MonoBehaviour
{
    //対象オブジェクトのImageとBoxCollider2Dの取得
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D boxCollider;

    //オブジェクトの伸び幅の指定
    [SerializeField] private float limit_X;
    [SerializeField] private float limit_Y;

    //縮小の動作まで行うかの指定
    [SerializeField] private bool reverse;

    //縮小までの時間の指定
    [SerializeField] private float interval = 1;

    private bool isOpend = false;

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

        // オブジェクトが破棄されたときにキャンセルするトークン
        var token = this.GetCancellationTokenOnDestroy();

        try
        {
            await scaffold.rectTransform.DOSizeDelta
                (new Vector2(limit_X, limit_Y), 0.5f)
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
                // オブジェクトが破棄されたらキャンセル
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
            // オブジェクト破棄によるキャンセル時は何もしない
        }
    }
}
