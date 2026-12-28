using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using System;

public class WarpAnimation : MonoBehaviour
{
    //対象オブジェクト１、２のImageの取得
    [SerializeField] private Image warpImage1;
    [SerializeField] private Image warpImage2;

    //ワープ時に見た目を変更させるSpriteの取得
    [SerializeField] private Sprite beforeSprite1;
    [SerializeField] private Sprite beforeSprite2;
    [SerializeField] private Sprite afterSprite1;
    [SerializeField] private Sprite afterSprite2;

    //ワープのクールタイム
    [SerializeField] private float interval;

    //アタッチしているオブジェクトがワープ前か後かの指定
    [SerializeField] private bool isWarped;

    //ワープさせる座標の設定
    [SerializeField] private float respawn_X_Before;
    [SerializeField] private float respawn_Y_Before;
    [SerializeField] private float respawn_X_After;
    [SerializeField] private float respawn_Y_After;
    
    //ワープ時にこのコライダーとPlayerが触れていたらワープさせる
    [SerializeField] private BoxCollider2D boxCollider;

    public void OnClickWarp()
    {
        AudioController.Instance.WarpSE();
        Warp().Forget();
    }

    public async UniTask Warp()
    {
        //ワープ時の見た目の変更とBoxColiderのOnOff制御
        warpImage1.sprite = afterSprite1;
        warpImage2.sprite = afterSprite2;

        boxCollider.enabled = true;
        await UniTask.Delay(TimeSpan.FromSeconds(interval));
        boxCollider.enabled = false;

        warpImage1.sprite = beforeSprite1;
        warpImage2.sprite = beforeSprite2;
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isWarped)
            {
                //プレイヤーの座標変更
                RectTransform rectTransform = collision.gameObject.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(respawn_X_Before, respawn_Y_Before);
            }
            else
            {
                RectTransform rectTransform = collision.gameObject.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(respawn_X_After, respawn_Y_After);
            }
        }

    }
}

