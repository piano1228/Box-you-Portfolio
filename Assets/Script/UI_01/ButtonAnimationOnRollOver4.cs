using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class ButtonAnimationOnRollOver4 : UIBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image fillImage;

    [SerializeField] private TextMeshProUGUI tmp;

    [SerializeField] private Color rollOverTextColor;

    private Color baseTextColor;



    protected override void Start()
    {
        base.Start();
        fillImage.rectTransform.sizeDelta = Vector2.zero;
        baseTextColor = tmp.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        fillImage.rectTransform.DOSizeDelta(Vector2.one * 400, 0.25f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play();

        tmp.DOColor(rollOverTextColor,0.25f)
            .SetLink(gameObject) 
            .Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        fillImage.rectTransform.DOSizeDelta(Vector2.zero, 0.25f)
             .SetEase(Ease.OutCubic)
             .SetLink(gameObject)
             .Play();

        tmp.DOColor(baseTextColor, 0.25f)
            .SetLink(gameObject)
            .Play();
    }

}
