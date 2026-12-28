using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class ImageExpand : MonoBehaviour
{
    [SerializeField] private Image firstImage;
    [SerializeField] private Image secondImage;
    [SerializeField] private Image lightBlueImage;

    //無敵の時間、クールタイムの指定
    [SerializeField] private float duration = 2.0f;
    [SerializeField] private float coolDuration = 0.5f;

    [SerializeField] private GameObject player;
    [SerializeField] private string originLayer = "Player";
    [SerializeField] private string noDamageLayer = "NoDamage";


    private Vector2 firstSize;
    private Vector2 secondSize;

    private bool isAnimating = false;

    private void Start()
    {
        RectTransform firstRect = firstImage.rectTransform;
        RectTransform secondRect = secondImage.rectTransform;

        // 中心を基準にする
        firstRect.pivot = new Vector2(0.5f, 0.5f);
        secondRect.pivot = new Vector2(0.5f, 0.5f);

        // 完成サイズを保存
        firstSize = firstRect.sizeDelta;
        secondSize = secondRect.sizeDelta;

        // 最初は0サイズ
        firstRect.sizeDelta = Vector2.zero;
        secondRect.sizeDelta = Vector2.zero;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isAnimating)
        {
            AudioController.Instance.MutekiSE();
            ExpandImages().Forget();
        }
    }

    private async UniTask ExpandImages()
    {
        isAnimating = true;
        player.layer=LayerMask.NameToLayer(noDamageLayer);
        lightBlueImage.gameObject.SetActive(false);
        RectTransform firstRect = firstImage.rectTransform;
        RectTransform secondRect = secondImage.rectTransform;

        // 最初に0サイズに戻す
        firstRect.sizeDelta = Vector2.zero;
        secondRect.sizeDelta = Vector2.zero;

        // FirstImageを広げる
        await firstRect
            .DOSizeDelta(firstSize, duration)
            .SetEase(Ease.InSine)
            .SetLink(firstRect.gameObject)
            .Play()
            .AsyncWaitForCompletion();

        lightBlueImage.gameObject.SetActive(true);
        player.layer = LayerMask.NameToLayer(originLayer);

        // SecondImageを広げる
        await secondRect
            .DOSizeDelta(secondSize, coolDuration)
            .SetEase(Ease.InSine)
            .SetLink(secondRect.gameObject)
            .Play()
            .AsyncWaitForCompletion();

        isAnimating = false;
    }
}