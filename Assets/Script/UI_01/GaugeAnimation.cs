using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GaugeAnimation : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    void Start()
    {
        fillImage.DOFillAmount(1.0f,3f)
            .SetEase(Ease.InCubic)
            .SetLoops(-1)
            .SetLink(fillImage.gameObject)
            .Play();
    }

}
