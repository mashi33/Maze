using UnityEngine;
using System.Collections.Generic;

public class LocalLeaderboard : MonoBehaviour
{
    private const int MaxScores = 5; // පෙන්වන උපරිම ලකුණු ගණන (Top 5)

    // අලුත් ලකුණක් එකතු කිරීම සහ අනුපිළිවෙලට සැකසීම (අඩු කාලයක් ගත් අය මුලට පැමිණේ)
    public static void AddScore(string playerName, float score)
    {
        List<ScoreEntry> scores = GetScores();

        scores.Add(new ScoreEntry { name = playerName, score = score });
        scores.Sort((x, y) => x.score.CompareTo(y.score)); // කුඩා කාලය (වේගයෙන් දිනූ අය) මුලට දැමීම

        if (scores.Count > MaxScores)
        {
            scores.RemoveAt(scores.Count - 1); // Top 5 ට වැඩි නම් ඉවත් කිරීම
        }

        SaveScores(scores);
    }

    // සුරැකී ඇති ලකුණු ලැයිස්තුව ලබා ගැනීම
    public static List<ScoreEntry> GetScores()
    {
        List<ScoreEntry> scores = new List<ScoreEntry>();
        for (int i = 0; i < MaxScores; i++)
        {
            if (PlayerPrefs.HasKey("ScoreName_" + i))
            {
                string name = PlayerPrefs.GetString("ScoreName_" + i);
                float score = PlayerPrefs.GetFloat("ScoreValue_" + i);
                scores.Add(new ScoreEntry { name = name, score = score });
            }
        }
        return scores;
    }

    private static void SaveScores(List<ScoreEntry> scores)
    {
        for (int i = 0; i < scores.Count; i++)
        {
            PlayerPrefs.SetString("ScoreName_" + i, scores[i].name);
            PlayerPrefs.SetFloat("ScoreValue_" + i, scores[i].score);
        }
        PlayerPrefs.Save();
    }
}

[System.Serializable]
public struct ScoreEntry
{
    public string name;
    public float score;
}