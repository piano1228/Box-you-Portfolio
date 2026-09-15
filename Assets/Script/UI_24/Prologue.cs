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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Flow().Forget();
    }


    public async UniTask Flow()
    {
        AudioController.Instance.TutorialSE();
        await gameDisplayCreate.DisplayCreate();

        await charaMove.MoveToPosition(900, -490, 7);

        await UniTask.Delay(2000);

        AudioController.Instance.TutorialSE();
        await uICreateAnimation.UICreate();

        //textAnimation.textUI.SetActive(true);

        await UniTask.Delay(500);

        await textAnimation.ShowConversation();

        backGround.SetActive(false);

        AudioController.Instance.TutorialSE();
        await moveSceneAnimation.NextScene(nextScename);

        
    }

}
