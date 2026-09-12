using Cysharp.Threading.Tasks;
using UnityEngine;
using DG.Tweening;

public class CharaMove : MonoBehaviour
{
    [SerializeField] private RectTransform target;

    public async UniTask MoveToPosition(float x, float y, float duration)
    {
        await target
            .DOAnchorPos(new Vector2(x, y), duration)
            .SetEase(Ease.Linear)
            .Play()
            .AsyncWaitForCompletion();
            
    }
}
