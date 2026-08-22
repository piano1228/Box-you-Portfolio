using UnityEngine;
using UnityEngine.EventSystems;
using Coffee.UIEffects;

public class ButtonUIEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private UIEffect uiEffect;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // マウスがButtonに重なった時
        uiEffect.transitionFilter = TransitionFilter.Pattern;
        uiEffect.edgeMode=EdgeMode.Plain;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // マウスがButtonから離れた時
        uiEffect.transitionFilter = TransitionFilter.None;
        uiEffect.edgeMode = EdgeMode.None;

    }
}