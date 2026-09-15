using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class GoalController : MonoBehaviour
{

    [SerializeField] MoveSceneAnimation moveSceneAnimation;
    [SerializeField] string nextSceneName;
    [SerializeField] private GameObject backGround;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AudioController.Instance.GoalSE();
            backGround.SetActive(false);
            Destroy(gameObject);
            moveSceneAnimation.NextScene(nextSceneName).Forget();
        }
    }
}
