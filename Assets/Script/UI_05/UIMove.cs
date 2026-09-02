using UnityEngine;

public class UIMove : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private float moveSpeed=300f;
    void Update()
    {
        rectTransform.anchoredPosition += Vector2.left * moveSpeed * Time.deltaTime;
    }
}
