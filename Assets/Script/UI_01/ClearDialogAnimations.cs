using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ClearDialogAnimations : MonoBehaviour
{

    [SerializeField] private Image flameImage;
    [SerializeField] private GameObject clearDialogAnimations;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OpenAnimate()
    {
        clearDialogAnimations.SetActive(true);
        var sequence = DOTween.Sequence()
             .Append(flameImage.DOFade(1f, 0.2f))
             .Join(flameImage.rectTransform.DOSizeDelta(new Vector2(1000, flameImage.rectTransform.sizeDelta.y), 1f))
             .Append(flameImage.rectTransform.DOSizeDelta(new Vector2(1000, 700), 1f))
             .Play();
    }

    public void ClossAnimate()
    {
        var sequence = DOTween.Sequence()
             .Append(flameImage.DOFade(1f, 0.2f))
             .Join(flameImage.rectTransform.DOSizeDelta(new Vector2(1000, 2), 1f))
             .Append(flameImage.rectTransform.DOSizeDelta(new Vector2(0,2), 1f))
             .OnComplete(() =>
             {
                clearDialogAnimations.SetActive(false);
             })
             .Play();
    }
}
