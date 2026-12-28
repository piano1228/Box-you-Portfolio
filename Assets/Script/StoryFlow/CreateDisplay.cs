using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CreateDisplay : MonoBehaviour
{
    //対象オブジェクトのImageを取得
    [SerializeField] private Image moveSceneImage;

    private float originX = 1920;
    private float originY = 1080;
    private void Start()
    {
        CreateGameDisplay().Forget();
    }

    public async UniTask CreateGameDisplay()
    {
        //画面の形成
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
