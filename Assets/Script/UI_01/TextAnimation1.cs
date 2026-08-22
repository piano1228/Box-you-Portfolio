using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI; 

public class TextAnimation1 : MonoBehaviour
{

    //[SerializeField] private TextMeshProUGUI tmp;
    [SerializeField] private Text tmp;

    void Start()
    {
        var text = tmp.text;
        tmp.text = "";
        tmp.DOText(text, text.Length * 0.1f)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(gameObject)
            .Play();
    }
}
