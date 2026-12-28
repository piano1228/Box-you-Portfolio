using UnityEngine;

//CHANGEボタンによって色が変更されるオブジェクトにアタッチする
public class KillPlayer_STAGE4 : MonoBehaviour
{
    [SerializeField] private float respawn_X = 0f;
    [SerializeField] private float respawn_Y = 0f;
    [SerializeField] private ChangeColor changeColor;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && changeColor.isRed)
        {
            RectTransform rectTransform = collision.gameObject.GetComponent<RectTransform>();
            AudioController.Instance.DamageSE();
            //Playerをスタート位置へ
            rectTransform.anchoredPosition = new Vector2(respawn_X, respawn_Y);
        }
    }
}