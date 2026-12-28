using Cysharp.Threading.Tasks;
using UnityEngine;

public class HighJump : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private float highJumpForce=21f;
    private float originalJumpForce;
    private bool isOpend=false;
    private void Start()
    {
        //playerの最初のジャンプ力を取得
        originalJumpForce = player.jumpForce;
    }

    public void OnClickHighJump()
    {
        if (!isOpend)
        {
            AudioController.Instance.HighJumpSE();
            GiveHighJump().Forget();
        }
    }

    private async UniTask GiveHighJump()
    {
        isOpend = true;

        //ジャンプ力の増加
        player.jumpForce = highJumpForce;

        //ジャンプの検知
        await UniTask.WaitUntil(() => Input.GetKeyDown(KeyCode.W));
        await UniTask.WaitUntil(() => !player.IsGrounded);
        await UniTask.WaitUntil(() => player.IsGrounded);

        //ジャンプ力のリセット
        player.jumpForce = originalJumpForce;

        isOpend = false;
    }
}
