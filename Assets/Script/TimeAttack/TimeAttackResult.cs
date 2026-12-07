
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TimeAttackResult : MonoBehaviour
{
    [Header("Ranking")]
    [SerializeField] private Text[] rankingTexts;

    [Header("My Clear Time")]
    [SerializeField] private Text myClearTimeText;

    private void Start()
    {
        // 自分のクリアタイムを取得
        float myTime = TimeAttackManager.Instance.ClearTime;

        int minutes = Mathf.FloorToInt(myTime / 60f);
        int seconds = Mathf.FloorToInt(myTime % 60f);
        int milliseconds = Mathf.FloorToInt((myTime % 1f) * 1000f);

        myClearTimeText.text =
            $"{minutes:00}:{seconds:00}.{milliseconds:000}";

        // ランキングを取得
        List<TimeAttackManager.TimeRecord> ranking =
            TimeAttackManager.Instance.GetRanking();

        for (int i = 0; i < rankingTexts.Length; i++)
        {
            if (i < ranking.Count)
            {
                float time = ranking[i].time;

                int rankMinutes = Mathf.FloorToInt(time / 60f);
                int rankSeconds = Mathf.FloorToInt(time % 60f);
                int rankMilliseconds =
                    Mathf.FloorToInt((time % 1f) * 1000f);

                rankingTexts[i].text =
                    $"{i + 1}位  {rankMinutes:00}:{rankSeconds:00}.{rankMilliseconds:000}";
            }
            else
            {
                rankingTexts[i].text = $"{i + 1}位  --:--.---";
            }
        }
    }
}
