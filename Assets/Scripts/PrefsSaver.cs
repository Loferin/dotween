using UnityEngine;

public class PrefsSaver : ISaver
{
    private Score _score;

    public PrefsSaver(Score score)
    {
        _score = score;
    }

    public void SaveScore(string path = null)
    {
        PlayerPrefs.SetInt("score", _score.Value);
        PlayerPrefs.Save();
    }
}
