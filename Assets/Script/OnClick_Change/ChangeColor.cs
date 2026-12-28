using UnityEngine;
using UnityEngine.UI;
public class ChangeColor: MonoBehaviour
{
    //対象オブジェクトのImageの取得
    [SerializeField] private Image targetImage;

    //2種類のスプライトの取得
    [SerializeField] private Sprite redSprite;
    [SerializeField] private Sprite blueSprite;

    [SerializeField] public bool isRed;

    private void Start()
    {
        //対象オブジェクトのスプライトの指定
        targetImage.sprite = isRed ? redSprite : blueSprite;
    }

    public void OnClickChangeColor()
    {
        AudioController.Instance.ChangeSE();
        //色の反転
        isRed = !isRed;
        targetImage.sprite = isRed ? redSprite : blueSprite;
    }
}
