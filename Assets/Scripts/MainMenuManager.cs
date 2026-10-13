using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement menuPanel;
    private Button startButton;
    private TextField nicknameField; 

    public static string currentPlayerName = "Player"; 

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

        // Get Nickname TextField 
        nicknameField = root.Q<TextField>("NicknameField");
        if (nicknameField == null)
        {
            Debug.LogWarning("MainMenuManager: 'NicknameField' Not found in UXML! Use name as 'Player' automatically.");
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
        // Get name of the Text field 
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