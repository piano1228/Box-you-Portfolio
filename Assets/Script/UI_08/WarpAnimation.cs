using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;



public class WarpAnimation : MonoBehaviour
{
    [SerializeField] private Image warpImage1;
    [SerializeField] private Image warpImage2;
    [SerializeField] private Sprite beforeSprite1;
    [SerializeField] private Sprite beforeSprite2;

    [SerializeField] private Sprite afterSprite1;
    [SerializeField] private Sprite afterSprite2;
    [SerializeField] private float interval;

    [SerializeField] private bool isWarped;

    [SerializeField] private float respawn_X_Before;
    [SerializeField] private float respawn_Y_Before;
    [SerializeField] private float respawn_X_After;
    [SerializeField] private float respawn_Y_After;

    [SerializeField] private BoxCollider2D collider;

    public void OnClickWarp()
    {
        AudioController.Instance.WarpSE();
        Warp().Forget();
    }

    public async UniTask Warp()
    {

        warpImage1.sprite = afterSprite1;
        warpImage2.sprite = afterSprite2;

        collider.enabled = true;
        await UniTask.Delay(TimeSpan.FromSeconds(interval));
        collider.enabled = false;

        warpImage1.sprite = beforeSprite1;
        warpImage2.sprite = beforeSprite2;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            if (isWarped)
            {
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

