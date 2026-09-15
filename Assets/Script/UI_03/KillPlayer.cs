using UnityEngine;

public class KillPlayer : MonoBehaviour
{
    [SerializeField] private float respawn_X;
    [SerializeField] private float respawn_Y;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            RectTransform rectTransform = collision.gameObject.GetComponent<RectTransform>();
            //Debug.Log("G‚ê‚Ä‚éƒjƒƒƒ“");
            AudioController.Instance.DamageSE();
            rectTransform.anchoredPosition = new Vector2(respawn_X, respawn_Y);
        }
    }

}
