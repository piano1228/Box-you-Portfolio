using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
public class UICreateAnimation : MonoBehaviour
{
    //対象オブジェクトの取得
    [SerializeField] private Image textUI_1;
    [SerializeField] private Image textUI_2;
    [SerializeField] private Image textUI_3;

    [SerializeField] public GameObject ui;

    public async UniTask UICreate()
    {
        //対象オブジェクト全てを横、縦の順で拡張
        await UniTask.WhenAll(
        textUI_1.rectTransform
            .DOSizeDelta(new Vector2(960, 4), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion()
            .AsUniTask(),

        textUI_2.rectTransform
            .DOSizeDelta(new Vector2(480, 4), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion()
            .AsUniTask(),

        textUI_3.rectTransform
            .DOSizeDelta(new Vector2(240, 4), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion()
            .AsUniTask()
            );

        await UniTask.WhenAll(
        textUI_1.rectTransform
            .DOSizeDelta(new Vector2(960, 360), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion()
            .AsUniTask(),

        textUI_2.rectTransform
            .DOSizeDelta(new Vector2(480, 45), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion()
            .AsUniTask(),

        textUI_3.rectTransform
            .DOSizeDelta(new Vector2(240, 45), 0.5f)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .Play()
            .AsyncWaitForCompletion()
            .AsUniTask()
            );
    }
}
