using System;
using System.Collections.Generic;
using UnityEngine;

public class ChatTextFromCsvProvider : MonoBehaviour
{
    [Header("VTuberチャット用CSV")]
    [Tooltip("投稿者名,投稿時間,投稿内容 の3カラムを持つCSV(TextAsset)")]
    [SerializeField] private TextAsset csvFile;

    /// <summary>CSVから読み込んだ「投稿内容」だけを保持するリスト</summary>
    private readonly List<string> _messages = new List<string>();

    private void Awake()
    {
        LoadCsv();
    }

    /// <summary>
    /// インスペクタで指定したCSVから投稿内容だけを読み込む
    /// </summary>
    private void LoadCsv()
    {
        _messages.Clear();

        if (csvFile == null)
        {
            Debug.LogWarning("[ChatCsvRandomTextProvider] csvFile が設定されていません。");
            return;
        }

        // 改行コード(\r\n / \n / \r)を全部分割対象にする
        string[] lines = csvFile.text.Split(
            new[] { '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries
        );

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            // 1行目はヘッダー想定なのでスキップ
            if (i == 0 && line.Contains("投稿内容"))
                continue;

            // 今回のCSVはカンマを含まない想定なので単純Split
            string[] cols = line.Split(',');

            if (cols.Length < 3)
            {
                Debug.LogWarning($"[ChatCsvRandomTextProvider] カラム数が足りません: {line}");
                continue;
            }

            string content = cols[2].Trim();

            if (!string.IsNullOrEmpty(content))
            {
                _messages.Add(content);
            }
        }

        Debug.Log($"[ChatCsvRandomTextProvider] CSV読み込み完了: {_messages.Count} 件のメッセージ");
    }

    /// <summary>
    /// CSVからランダムに投稿内容を1件返す
    /// </summary>
    public string GetRandomText()
    {
        if (_messages.Count == 0)
        {
            Debug.LogWarning("[ChatCsvRandomTextProvider] メッセージが読み込まれていません。空文字を返します。");
            return string.Empty;
        }

        int index = UnityEngine.Random.Range(0, _messages.Count);
        return _messages[index];
    }
}
