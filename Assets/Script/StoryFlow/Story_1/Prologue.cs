using Cysharp.Threading.Tasks;
using UnityEngine;

public class Prologue : MonoBehaviour
{
    [SerializeField] private GameDisplayCreate gameDisplayCreate;
    [SerializeField] private TextAnimation textAnimation;
    [SerializeField] private CharaMove charaMove;
    [SerializeField] private UICreateAnimation uICreateAnimation;
    [SerializeField] private MoveSceneAnimation moveSceneAnimation;
    [SerializeField] private GameObject backGround;
    [SerializeField] private string nextScename;

    void Start()
    {
        Flow().Forget();
    }

    public async UniTask Flow()
    {
        await gameDisplayCreate.DisplayCreate();

        await charaMove.MoveToPosition(900, -486, 7);

        await UniTask.Delay(2000);

        AudioController.Instance.TutorialSE();
        await uICreateAnimation.UICreate();

        await UniTask.Delay(500);

        await textAnimation.ShowConversation();

        backGround.SetActive(false);

        AudioController.Instance.TutorialSE();
        await moveSceneAnimation.CloseGameDisplay_And_MoveNextScene(nextScename);
    }
}
