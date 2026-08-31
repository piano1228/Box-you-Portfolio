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
        Debug.Log("ŒÄ‚Î‚ê‚½‚æ");
        tweener?.Play();
    }

    public void OnClickPause()
    {
        tweener?.Pause();
    }

    public void  PlayAnimation()
    {
            tweener = scaffold.rectTransform.DOSizeDelta(new Vector2(x, y), animationSpeed)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    collider.size = scaffold.rectTransform.sizeDelta;
                })
                .SetLoops(-1, LoopType.Yoyo)
                //.SetAutoKill(false)
                .Play();
    }
}


