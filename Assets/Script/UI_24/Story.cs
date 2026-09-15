using Cysharp.Threading.Tasks;
using UnityEngine;

public class Story : MonoBehaviour
{
    [SerializeField] private GameDisplayCreate gameDisplayCreate;
    [SerializeField] private TextAnimation textAnimation;
    [SerializeField] private UICreateAnimation uICreateAnimation;
    [SerializeField] private MoveSceneAnimation moveSceneAnimation;
    [SerializeField] private GameObject backGround;
    [SerializeField] private string nextScename;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Story1().Forget();
    }


    public async UniTask Story1()
    {
        await gameDisplayCreate.DisplayCreate();

        await UniTask.Delay(1500);

        AudioController.Instance.TutorialSE();
        await uICreateAnimation.UICreate();

        await UniTask.Delay(500);

        await textAnimation.ShowConversation();

        backGround.SetActive(false);

        AudioController.Instance.TutorialSE();
        await moveSceneAnimation.NextScene(nextScename);
    }

}