using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UpDownAnimation : MonoBehaviour
{
    //対象オブジェクトのImageとBoxCollider2Dの取得
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D boxCollider;

    //対象オブジェクトの初期値指定
    [SerializeField] private float obuject_X;
    [SerializeField] private float obuject_Y;

    //UP、DOWNの回数制限の指定
    [SerializeField] private int upLimitIndex;
    [SerializeField] private int downLimitIndex;
    
    //上がり幅、下がり幅の指定
    [SerializeField] private float addY;

    private bool isOpendUp = false;
    private bool isOpendDown = false;
    private int upIndex=0;
    private int downIndex=0;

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
        if (upLimitIndex > upIndex)
        {
            isOpendUp = true;

            obuject_Y += addY;
            upIndex++;
            downIndex--;

            await scaffold.rectTransform.DOAnchorPos
                (new Vector2(obuject_X, obuject_Y), 0.5f)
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
    }
    public async UniTask Down()
    {
        if (downLimitIndex > downIndex)
        {
            isOpendDown = true;

            obuject_Y -= addY;
            downIndex++;
            upIndex--;

            await scaffold.rectTransform.DOAnchorPos
                (new Vector2(obuject_X, obuject_Y), 0.5f)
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
    }
}
