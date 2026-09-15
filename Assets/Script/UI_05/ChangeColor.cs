using UnityEngine;
using UnityEngine.UI;

public class ChangeColor: MonoBehaviour
{
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite redSprite;
    [SerializeField] private Sprite blueSprite;

    [SerializeField] public bool isRed;

    private void Start()
    {
        targetImage.sprite = isRed ? redSprite : blueSprite;
    }

    public void OnClickChangeColor()
    {
        AudioController.Instance.ChangeSE();
        isRed = !isRed;

        targetImage.sprite = isRed ? redSprite : blueSprite;
    }
}
