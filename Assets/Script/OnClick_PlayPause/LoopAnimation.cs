using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
public class LoopAnimation : MonoBehaviour
{
    //対象オブジェクトのImageとBoxCollider2Dの取得
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D boxCollider;

    //アニメーションの再生と停止を管理する変数
    private Tweener tweener;

    //オブジェクトの伸び幅の指定
    [SerializeField] private float limit_X;
    [SerializeField] private float limit_Y;

    [SerializeField] private float animationSpeed;
    private void Start()
    {
        PlayAnimation();
    }
    public void OnClickPlay()
    {
        if (tweener != null && tweener.IsActive() && !tweener.IsPlaying())
        {
            tweener.Play();
            AudioController.Instance.PlaySE();
        }
    }
    public void OnClickPause()
    {
        if (tweener != null && tweener.IsActive() && tweener.IsPlaying())
        {
            tweener.Pause();
            AudioController.Instance.PauseSE();
        }
    }
    public void PlayAnimation()
    {
        tweener = scaffold.rectTransform.DOSizeDelta(new Vector2(limit_X, limit_Y), animationSpeed)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnUpdate(() =>
            {
                boxCollider.size = scaffold.rectTransform.sizeDelta;
            })
            .SetLoops(-1, LoopType.Yoyo)//無限ループ
            .Play();
    }
}


