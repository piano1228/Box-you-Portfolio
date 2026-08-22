using Cysharp.Threading.Tasks;
using UnityEngine;

public class GoalController : MonoBehaviour
{

    [SerializeField] MoveSceneAnimation moveSceneAnimation;
    [SerializeField] string nextSceneName;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            moveSceneAnimation.NextScene(nextSceneName).Forget();
        }
    }
}
