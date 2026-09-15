using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextAnimation : MonoBehaviour
{
    [SerializeField] private Text tmp;
    [SerializeField] public GameObject textUI;

    [TextArea]
    [SerializeField] private string[] conversations;

    [SerializeField] private float textSpeed = 0.1f;

    // 何文字ごとにSEを鳴らすか
    [SerializeField] private int seInterval = 3;

    private int currentIndex = 0;
    private Tween textTween;

    private bool isConversation = false;

    // 最後の会話まで終わったことを通知する
    private UniTaskCompletionSource conversationCompletion;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (isConversation)
            {
                NextConversation();
            }
        }
    }

    private void NextConversation()
    {
        // 文字送り途中なら全文表示
        if (textTween != null &&
            textTween.IsActive() &&
            textTween.IsPlaying())
        {
            textTween.Complete();
            return;
        }

        // 次の会話へ
        currentIndex++;

        // 最後まで終わった
        if (currentIndex >= conversations.Length)
        {
            isConversation = false;

            conversationCompletion.TrySetResult();

            return;
        }

        // 次の文章を表示
        ShowCurrentConversation();
    }

    // Flowなどから呼ぶ
    public async UniTask ShowConversation()
    {
        currentIndex = 0;
        isConversation = true;

        conversationCompletion = new UniTaskCompletionSource();

        ShowCurrentConversation();

        // 最後の会話まで待つ
        await conversationCompletion.Task;
    }

    // 現在の文章を表示する
    private void ShowCurrentConversation()
    {
        tmp.text = "";

        string text = conversations[currentIndex];

        int previousCharCount = 0;

        textTween = tmp.DOText(
            text,
            text.Length * textSpeed
        )
        .SetEase(Ease.Linear)
        .SetLink(gameObject)
        .OnUpdate(() =>
        {
            int currentCharCount = tmp.text.Length;

            // 文字が増えたとき
            if (currentCharCount > previousCharCount)
            {
                // 指定文字数ごとにSE
                if (currentCharCount % seInterval == 0)
                {
                    char currentChar = tmp.text[currentCharCount - 1];

                    // 句読点や空白ではSEを鳴らさない
                    if (!IsPunctuation(currentChar))
                    {
                        AudioController.Instance.MoziokuriSE();
                    }
                }
            }

            previousCharCount = currentCharCount;
        })
        .Play();
    }

    // SEを鳴らしたくない文字
    private bool IsPunctuation(char c)
    {
        return c == ' ' ||
               c == '　' ||
               c == '、' ||
               c == '。' ||
               c == '！' ||
               c == '？' ||
               c == '!' ||
               c == '?' ||
               c == '、' ||
               c == '.' ||
               c == '…';
    }
}
