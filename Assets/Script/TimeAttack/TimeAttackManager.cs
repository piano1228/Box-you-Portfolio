using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public class TimeAttackManager : MonoBehaviour
{
    // シーン間で共有するインスタンス
    public static TimeAttackManager Instance { get; private set; }

    [Header("Scene Settings")]
    [SerializeField] private string startSceneName = "GameStart";
    [SerializeField] private string finishSceneName = "GameClear";

    // タイム計測用のストップウォッチ
    private Stopwatch stopwatch = new Stopwatch();

    // ゲームクリア時のタイム
    public float ClearTime { get; private set; }

    // ランキング保存用のPlayerPrefsキー
    private const string SaveKey = "TimeAttackRanking";

    // 1件分のタイム記録
    [System.Serializable]
    public class TimeRecord
    {
        public float time;
    }

    // 複数のタイム記録をまとめて管理するクラス
    [System.Serializable]
    public class TimeRecordList
    {
        public List<TimeRecord> records = new List<TimeRecord>();
    }

    private void Awake()
    {
        // インスタンスが存在しない場合、自身を登録してシーン間で保持する
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // シーンが切り替わった際に呼び出されるイベントを登録
        SceneManager.sceneLoaded += OnSceneLoaded;

        // 起動時点のシーンに応じてタイマーを制御
        CheckScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        // 自身が登録済みのインスタンスであればイベント登録を解除
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // シーン読み込み完了時に呼び出される
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UnityEngine.Debug.Log("Scene Loaded: " + scene.name);

        // 読み込まれたシーンに応じてタイマーを制御
        CheckScene(scene.name);
    }

    // シーン名に応じてタイマーの開始・停止を切り替える
    private void CheckScene(string sceneName)
    {
        // スタートシーンに移動した場合，タイマーをリセットして計測開始
        if (sceneName == startSceneName)
        {
            stopwatch.Reset();
            stopwatch.Start();
        }

        // クリアシーンに移動し，タイマーが動作中の場合は計測終了
        if (sceneName == finishSceneName && stopwatch.IsRunning)
        {
            stopwatch.Stop();

            // 計測したクリアタイムを秒単位で取得
            ClearTime = (float)stopwatch.Elapsed.TotalSeconds;

            // クリアタイムをランキングに保存
            SaveRanking(ClearTime);
        }
    }

    // クリアタイムをランキングに追加して保存する
    private void SaveRanking(float time)
    {
        TimeRecordList data = new TimeRecordList();

        // 保存済みのランキングデータを取得
        string json = PlayerPrefs.GetString(SaveKey, "");

        if (!string.IsNullOrEmpty(json))
        {
            data = JsonUtility.FromJson<TimeRecordList>(json);
        }

        // 新しいクリアタイムをランキングに追加
        data.records.Add(new TimeRecord { time = time });

        // タイムが短い順に並べ替え，上位5件のみ残す
        data.records = data.records
            .OrderBy(record => record.time)
            .Take(5)
            .ToList();

        // JSON形式に変換してPlayerPrefsに保存
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    // 保存されているランキングを取得する
    public List<TimeRecord> GetRanking()
    {
        // 保存済みのランキングデータを取得
        string json = PlayerPrefs.GetString(SaveKey, "");

        // データが存在しない場合は空のリストを返す
        if (string.IsNullOrEmpty(json))
        {
            return new List<TimeRecord>();
        }

        // JSON形式のデータをTimeRecordListに変換
        TimeRecordList data = JsonUtility.FromJson<TimeRecordList>(json);

        // タイムが短い順に並べ替え，上位5件を返す
        return data.records
            .OrderBy(record => record.time)
            .Take(5)
            .ToList();
    }
}