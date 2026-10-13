using UnityEngine;
using System.Collections.Generic;

public class LocalLeaderboard : MonoBehaviour
{
    private const int MaxScores = 5; // Top 5

    // Add new marks and correct the order (Least time spent, come top)
    public static void AddScore(string playerName, float score)
    {
        List<ScoreEntry> scores = GetScores();

        scores.Add(new ScoreEntry { name = playerName, score = score });
        scores.Sort((x, y) => x.score.CompareTo(y.score)); // Win by min time, add first 

        if (scores.Count > MaxScores)
        {
            scores.RemoveAt(scores.Count - 1); // Less than top 5, not show
        }

        SaveScores(scores);
    }

    // Get the saved list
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