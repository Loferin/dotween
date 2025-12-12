using UnityEngine;
using System.IO;

public class JsonSaver : ISaver
{
    private Score _score;

    public JsonSaver(Score score)
    {
        _score = score;
    }

    public void SaveScore(string path)
    {
        if (string.IsNullOrEmpty(path)) return;

        string json = JsonUtility.ToJson(new Wrapper(_score.Value));
        File.WriteAllText(path, json);
    }

    [System.Serializable]
    private struct Wrapper
    {
        public int value;
        public Wrapper(int v){ value = v; }
    }
}
