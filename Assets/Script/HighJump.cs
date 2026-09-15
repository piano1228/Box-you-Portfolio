using Cysharp.Threading.Tasks;
using UnityEngine;

public class HighJump : MonoBehaviour
{
    [SerializeField] private float highJumpForce=21f;
    private bool isClicked=false;
    [SerializeField] Player player;
    private float originalJumpForce;


    private void Start()
    {
        originalJumpForce = player.jumpForce;
    }

    public void OnClickHighJump()
    {
        if (!isClicked)
        {
            AudioController.Instance.HighJumpSE();
            GiveHighJump().Forget();
        }
    }

    private async UniTask GiveHighJump()
    {
        isClicked = true;
        player.jumpForce = highJumpForce;
        await UniTask.WaitUntil(() => Input.GetKeyDown(KeyCode.W));
        await UniTask.WaitUntil(() => !player.IsGrounded);
        await UniTask.WaitUntil(() => player.IsGrounded);
        player.jumpForce = originalJumpForce;
        isClicked = false;
    }

    /*private void OnDestroy()
    {
        if (player != null)
        {
            player.jumpForce = originalJumpForce;
        }
    }*/


}
