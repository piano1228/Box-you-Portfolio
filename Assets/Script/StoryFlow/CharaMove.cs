using Cysharp.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

public class CharaMove : MonoBehaviour
{
    //対象オブジェクトの取得
    [SerializeField] private RectTransform target;

    public async UniTask MoveToPosition(float x, float y, float duration)
    {
        //対象オブジェクトを指定座標へ移動
        await target
            .DOAnchorPos(new Vector2(x, y), duration)
            .SetEase(Ease.Linear)
            .Play()
            .AsyncWaitForCompletion();   
    }
}
