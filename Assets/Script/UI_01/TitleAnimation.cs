using DG.Tweening;
using UnityEditorInternal;
using UnityEngine;

public class TitleAnimation : MonoBehaviour
{
    [SerializeField] private Transform titleTransform;
    void Start()
    {
        titleTransform.DOScale(Vector3.zero, 3f)
            .SetEase(Ease.OutBounce)
            .SetLoops(-1, LoopType.Yoyo)
            .Play();
    }

}
