using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameWinManager : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement congratsPanel;
    private Button restartButton;
    private Label leaderboardLabel; // Ranks පෙන්වන ලේබලය

    private float gameStartTime;

    void Start()
    {
        gameStartTime = Time.time;

        uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null) return;

        var root = uiDocument.rootVisualElement;

        congratsPanel = root.Q<VisualElement>("CongratulationPanel");
        restartButton = root.Q<Button>("RestartButton");
        leaderboardLabel = root.Q<Label>("LeaderboardLabel"); // UXML එකේ ඇති Label එක

        if (congratsPanel != null)
        {
            congratsPanel.style.display = DisplayStyle.None;
        }

        if (restartButton != null)
        {
            restartButton.clicked += () => {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            };
        }
    }

    public void ShowVictoryScreen()
    {
        float totalTimeTaken = Time.time - gameStartTime;

        // Local Leaderboard එකට නම සහ ගත් කාලය ඇතුළත් කිරීම
        LocalLeaderboard.AddScore(MainMenuManager.currentPlayerName, totalTimeTaken);

        if (congratsPanel != null)
        {
            congratsPanel.style.display = DisplayStyle.Flex;
        }

        // Leaderboard ලැයිස්තුව UI එකට Load කිරීම
        if (leaderboardLabel != null)
        {
            List<ScoreEntry> scores = LocalLeaderboard.GetScores();
            string leaderboardText = "=== TOP RANKS ===\n";
            int rank = 1;
            foreach (var entry in scores)
            {
                leaderboardText += $"{rank}. {entry.name} - {entry.score:F2}s\n";
                rank++;
            }
            leaderboardLabel.text = leaderboardText;
        }

        Time.timeScale = 0f;
        
        // මෙතැනදී UnityEngine.Cursor ලෙස හරියටම සඳහන් කරන්න
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }
}