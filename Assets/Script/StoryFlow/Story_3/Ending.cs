using Cysharp.Threading.Tasks;
using UnityEngine;

public class Ending : MonoBehaviour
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
        Ending1().Forget();
    }

    public async UniTask Ending1()
    {
        await gameDisplayCreate.DisplayCreate();

        await charaMove.MoveToPosition(480, -486, 7);

        AudioController.Instance.TutorialSE();
        uICreateAnimation.ui.SetActive(true);

        await textAnimation.ShowConversation();

        backGround.SetActive(false);

        AudioController.Instance.TutorialSE();
        await moveSceneAnimation.CloseGameDisplay_And_MoveNextScene(nextScename);
    }
}

