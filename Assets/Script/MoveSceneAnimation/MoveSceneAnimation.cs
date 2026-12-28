using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MoveSceneAnimation : MonoBehaviour
{
    //対象オブジェクトのImageを取得
    [SerializeField] private Image moveSceneImage;
    private float originX=1920;

    public async UniTask CloseGameDisplay_And_MoveNextScene(string nextSceneName)
    {
        //画面を閉じる
        await moveSceneImage.rectTransform.DOSizeDelta
            (new Vector2(originX, 2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion();

        await moveSceneImage.rectTransform.DOSizeDelta
            (new Vector2(0, 2), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion();

        //シーン移動
        await SceneManager.LoadSceneAsync(nextSceneName);
    }
}
