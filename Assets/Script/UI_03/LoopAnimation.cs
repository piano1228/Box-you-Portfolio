using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LoopAnimation : MonoBehaviour
{
    [SerializeField] private Image scaffold;
    [SerializeField] private BoxCollider2D boxCollider;

    private Tweener tweener;

  //  [SerializeField] private bool reverse;  //k¬‚Ì“®ì‚Ü‚Ås‚¤‚©‚Ç‚¤‚©‚Ìbool

    [SerializeField] private float x = 0;
    [SerializeField] private float y = 0;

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

    public void  PlayAnimation()
    {
            tweener = scaffold.rectTransform.DOSizeDelta(new Vector2(x, y), animationSpeed)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    boxCollider.size = scaffold.rectTransform.sizeDelta;
                })
                .SetLoops(-1, LoopType.Yoyo)
                //.SetAutoKill(false)
                .Play();
    }
}


