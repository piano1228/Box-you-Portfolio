
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public class TimeAttackManager : MonoBehaviour
{
    public static TimeAttackManager Instance { get; private set; }

    [Header("Scene Settings")]
    [SerializeField] private string startSceneName = "GameStart";
    [SerializeField] private string finishSceneName = "GameClear";

    private Stopwatch stopwatch = new Stopwatch();

    public float ClearTime { get; private set; }

    private const string SaveKey = "TimeAttackRanking";

    [System.Serializable]
    public class TimeRecord
    {
        public float time;
    }

    [System.Serializable]
    public class TimeRecordList
    {
        public List<TimeRecord> records = new List<TimeRecord>();
    }

    private void Awake()
    {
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

        SceneManager.sceneLoaded += OnSceneLoaded;

        CheckScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UnityEngine.Debug.Log("Scene Loaded: " + scene.name);

        CheckScene(scene.name);

        CheckScene(scene.name);
    }

    private void CheckScene(string sceneName)
    {
        if (sceneName == startSceneName)
        {
            stopwatch.Reset();
            stopwatch.Start();

        }

        if (sceneName == finishSceneName && stopwatch.IsRunning)
        {
            stopwatch.Stop();

            ClearTime = (float)stopwatch.Elapsed.TotalSeconds;
            SaveRanking(ClearTime);
        }
    }

    private void SaveRanking(float time)
    {
        TimeRecordList data = new TimeRecordList();

        string json = PlayerPrefs.GetString(SaveKey, "");

        if (!string.IsNullOrEmpty(json))
        {
            data = JsonUtility.FromJson<TimeRecordList>(json);
        }

        data.records.Add(new TimeRecord { time = time });

        data.records = data.records
            .OrderBy(record => record.time)
            .Take(5)
            .ToList();

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public List<TimeRecord> GetRanking()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");

        if (string.IsNullOrEmpty(json))
        {
            return new List<TimeRecord>();
        }

        TimeRecordList data = JsonUtility.FromJson<TimeRecordList>(json);

        return data.records
            .OrderBy(record => record.time)
            .Take(5)
            .ToList();
    }
}
