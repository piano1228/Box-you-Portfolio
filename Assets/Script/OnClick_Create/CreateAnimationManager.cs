using Cysharp.Threading.Tasks;
using UnityEngine;

//CreateAnimation.csのCreate()を複数のオブジェクトに適応するときに使う
public class CreateAnimationManager : MonoBehaviour
{
    [SerializeField] private CreateAnimation[] createAnimations;
    private bool isOpend=false;

    public void OnClickCreateAll()
    {
        if (!isOpend)
        {
            CreateAll().Forget();
        }
    }
    private async UniTask CreateAll()
    {
        isOpend = true;
        AudioController.Instance.CreateSE();
        await UniTask.WhenAll(
            createAnimations[0].Create(),
            createAnimations[1].Create(),
            createAnimations[2].Create(),
            createAnimations[3].Create(),
            createAnimations[4].Create()
        );
        isOpend = false;
    }
}