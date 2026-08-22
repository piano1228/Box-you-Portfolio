using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMoveSceneAnimation : MonoBehaviour
{
    [SerializeField] private Image moveSceneImage;
    private float originX=1920;
    private float originY=1080;
    [SerializeField] private Player player;

    private void Start()
    {
        player.enabled = false;
        NextScene().Forget();
    }

    public async UniTask NextScene()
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

        player.enabled = true;
    }
}
