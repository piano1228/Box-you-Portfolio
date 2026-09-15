using Cysharp.Threading.Tasks;
using UnityEngine;

public class CreateAnimationManager : MonoBehaviour
{
    [SerializeField] private CreateAnimation[] createAnimations;
    private bool isClicked=false;

    public void OnClickCreateAll()
    {
        if (!isClicked)
        {
            CreateAll().Forget();
        }
    }

    private async UniTask CreateAll()
    {
        isClicked = true;
        AudioController.Instance.CreateSE();
        await UniTask.WhenAll(
            createAnimations[0].Create(),
            createAnimations[1].Create(),
            createAnimations[2].Create(),
            createAnimations[3].Create(),
            createAnimations[4].Create()
        );
        isClicked = false;
    }
}