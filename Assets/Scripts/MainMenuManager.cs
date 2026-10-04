using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement menuPanel;
    private Button startButton;
    private TextField nicknameField; // අලුතින් එකතු කරන ලදී

    public static string currentPlayerName = "Player"; // වෙනත් තැන්වලින් ලබා ගැනීමට

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("MainMenuManager: UIDocument component not found on this GameObject!");
            return;
        }

        var root = uiDocument.rootVisualElement;
        if (root == null)
        {
            Debug.LogError("MainMenuManager: rootVisualElement is null! Check if UXML is assigned properly.");
            return;
        }

        menuPanel = root.Q<VisualElement>("MainMenuPanel");
        if (menuPanel == null)
        {
            Debug.LogError("MainMenuManager: 'MainMenuPanel' not found in UXML! Check the name spelling.");
        }
        else
        {
            menuPanel.style.display = DisplayStyle.Flex;
        }

        // Nickname TextField එක ලබා ගැනීම
        nicknameField = root.Q<TextField>("NicknameField");
        if (nicknameField == null)
        {
            Debug.LogWarning("MainMenuManager: 'NicknameField' UXML එකේ හමු නොවීය! 'Player' ලෙස නම ස්වයංක්‍රීයව භාවිතා වේ.");
        }

        startButton = root.Q<Button>("StartButton");
        if (startButton == null)
        {
            Debug.LogError("MainMenuManager: 'StartButton' not found in UXML! Check the name spelling.");
        }
        else
        {
            startButton.clicked += OnStartClicked;
        }

        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    void OnStartClicked()
    {
        // Text field එකේ නම ලබා ගැනීම
        if (nicknameField != null && !string.IsNullOrEmpty(nicknameField.value))
        {
            currentPlayerName = nicknameField.value;
        }
        else
        {
            currentPlayerName = "Player_" + Random.Range(10, 99);
        }

        Debug.Log("Start Button Clicked! Player Name: " + currentPlayerName);
        
        if (menuPanel != null)
        {
            menuPanel.style.display = DisplayStyle.None;
        }

        Time.timeScale = 1f;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }
}