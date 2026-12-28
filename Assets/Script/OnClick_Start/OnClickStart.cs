using UnityEngine;
using Cysharp.Threading.Tasks;

public class OnClickStart : MonoBehaviour
{
    [SerializeField] private MoveSceneAnimation moveSceneAnimation;
    [SerializeField] private string nextSceneName;
    [SerializeField] private GameObject backGround;
    [SerializeField] private GameObject backGround1;

    public void OnClickNextScene()
    {
        AudioController.Instance.StartSE();
        backGround.SetActive(false);
        backGround1.SetActive(false);
        moveSceneAnimation.CloseGameDisplay_And_MoveNextScene(nextSceneName).Forget();
    }
}
