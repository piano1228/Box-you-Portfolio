using Cysharp.Threading.Tasks;
using UnityEngine;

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
            //ÉVÅ[Éìà⁄ìÆ
            moveSceneAnimation.CloseGameDisplay_And_MoveNextScene(nextSceneName).Forget();
        }
    }
}
