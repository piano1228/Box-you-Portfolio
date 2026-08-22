using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GaugeTextAnimation : MonoBehaviour
{

    [SerializeField] private Text tmp;
   // [SerializeField] private TextMeshProUGUI tmp1;

    void Start()
    {
        tmp.DOCounter(0, 1000, 3f)
            .SetEase(Ease.InCubic)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(gameObject)
            .Play();
    }

}
