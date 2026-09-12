using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameDisplayCreate : MonoBehaviour
{

    [SerializeField] private Image moveSceneImage;
    private float originX = 1920;
    private float originY = 1080;
    public async UniTask DisplayCreate()
    {
        await moveSceneImage.rectTransform.DOSizeDelta
           (new Vector2(originX, 2), 0.5f)
           .SetEase(Ease.OutCubic)
           .SetLink(gameObject)
           .Play()
           .AsyncWaitForCompletion();


        await moveSceneImage.rectTransform.DOSizeDelta
           (new Vector2(originX, originY), 0.5f)
           .SetEase(Ease.OutCubic)
           .SetLink(gameObject)
           .Play()
           .AsyncWaitForCompletion();
    }
}
