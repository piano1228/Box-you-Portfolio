using UnityEngine;
using System.IO;
using System;

public class ScreenShotCapturer : MonoBehaviour
{
    public static ScreenShotCapturer Instance { get; private set; }

    // 保存先フォルダ
    private string saveFolder =
        @"C:\Users\user\OneDrive\さよならを君に_ポートフォリオ\Box&You\PNG";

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
        }
    }

    private void Update()
    {
        // Sキーが押されたら
        if (Input.GetKeyDown(KeyCode.S))
        {
            CaptureScreenShot();
        }
    }

    // スクリーンショットを保存
    private void CaptureScreenShot()
    {
        // 保存先フォルダが存在しない場合は作成
        if (!Directory.Exists(saveFolder))
        {
            Directory.CreateDirectory(saveFolder);
        }

        // 日時をファイル名にする
        string fileName = "ScreenShot_" +
            DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";

        // 保存先のフルパスを作成
        string filePath = Path.Combine(saveFolder, fileName);

        // スクリーンショットを保存
        ScreenCapture.CaptureScreenshot(filePath);

        Debug.Log("スクリーンショットを保存しました: " + filePath);
    }
}