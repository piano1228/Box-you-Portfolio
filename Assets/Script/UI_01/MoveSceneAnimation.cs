using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MoveSceneAnimation : MonoBehaviour
{
    [SerializeField] private Image moveSceneImage;
    //[SerializeField] private string nextSceneName;
    private float originX=1920;
    //private float originY=1080;
    /*private void Awake()
    {
        originX = moveSceneImage.rectTransform.sizeDelta.x;
        originY = moveSceneImage.rectTransform.sizeDelta.y;
    }*/

    /*public void OnClickNextScene()
    {
        NextScene().Forget();
    }*/

    public async UniTask NextScene(string nextSceneName)
    {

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

        await SceneManager.LoadSceneAsync(nextSceneName);

       /* await moveSceneImage.rectTransform.DOSizeDelta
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
       */
    }
}
