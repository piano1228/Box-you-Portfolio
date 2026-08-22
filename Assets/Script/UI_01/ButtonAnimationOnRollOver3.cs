using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class ButtonAnimationOnRollOver3 : UIBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image fillImage;

    [SerializeField] private TextMeshProUGUI tmp;

    [SerializeField] private Color rollOverTextColor;

    private Color baseTextColor;

    protected override void Start()
    {
        base.Start();
        fillImage.fillAmount = 0;
        baseTextColor=tmp.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        fillImage.DOFillAmount(1f,0.25f).SetEase(Ease.OutCubic).Play();
        tmp.DOColor(rollOverTextColor,0.25f).Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        fillImage.DOFillAmount(0f, 0.25f).SetEase(Ease.OutCubic).Play();
        tmp.DOColor(baseTextColor, 0.25f).Play();
    }

}
