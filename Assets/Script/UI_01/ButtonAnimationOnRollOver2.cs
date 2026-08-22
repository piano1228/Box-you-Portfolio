using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimationOnRollOver2 : UIBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private CanvasGroup canvasGroup;

    protected override void Start()
    {
        base.Start();
       canvasGroup.alpha = 1.0f;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        canvasGroup.DOFade(0.5f, 0.25f)
            .SetLink(gameObject)
            .Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        canvasGroup.DOFade(1f, 0.25f)
            .SetLink(gameObject)
            .Play();
    }

}
