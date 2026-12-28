using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class ButtonAnimationOnRollOver4 : UIBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI tmp;

    //ボタン内のテキストの色の取得
    [SerializeField] private Color rollOverTextColor;
    private Color baseTextColor;

    protected override void Start()
    {
        base.Start();

        //ボタンの初期設定
        fillImage.rectTransform.sizeDelta = Vector2.zero;
        baseTextColor = tmp.color;
    }

    //ボタンにマウスが当たったときの処理
    public void OnPointerEnter(PointerEventData eventData)
    {
        fillImage.rectTransform.DOSizeDelta(Vector2.one * 400, 0.25f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play();

        //ボタンの文字の色の変更
        tmp.DOColor(rollOverTextColor,0.25f)
            .SetLink(gameObject) 
            .Play();
    }

    //ボタンからマウスが離れたときの処理
    public void OnPointerExit(PointerEventData eventData)
    {
        fillImage.rectTransform.DOSizeDelta(Vector2.zero, 0.25f)
             .SetEase(Ease.OutCubic)
             .SetLink(gameObject)
             .Play();

        //ボタンの文字の色の変更
        tmp.DOColor(baseTextColor, 0.25f)
            .SetLink(gameObject)
            .Play();
    }

}
