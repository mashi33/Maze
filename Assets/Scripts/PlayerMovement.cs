using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Animator anim;

    public float speed = 5f;
    public float rotationSpeed = 150f;
    public float gravity = -9.81f;
    public float jumpHeight = 2.0f;

    public float mouseSensitivity = 30.0f;
    public Transform playerCamera;

    private float xRotation = 0f;
    private Vector3 velocity;

    // ===== Key & Door =====
    private bool hasKey = false;
    private bool isDoorOpening = false;
    private bool isNearDoor = false;
    private bool isGameOver = false;

    [Header("UI")]
    public GameObject keyCollectedText;
    public GameObject pressEText;
    
    [Header("Game Win UI Manager")]
    public GameWinManager winManager; // UI Toolkit මඟින් සෑදූ GameWinManager මෙහි සම්බන්ධ කරන්න

    [Header("Door Controller")]
    public DoubleDoorController doubleDoorController; // DoubleDoorController මෙහි සම්බන්ධ කරන්න
    public float doorDetectDistance = 3f;

    // ===== Marks System =====
    [Header("Marks System")]
    public GameObject markPrefab;
    public int marksCount = 5;
    public float placeDistance = 3f;
    public float collectDistance = 2.5f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();

        if (controller == null)
        {
            gameObject.AddComponent<CharacterController>();
            controller = GetComponent<CharacterController>();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (keyCollectedText != null) keyCollectedText.SetActive(false);
        if (pressEText != null) pressEText.SetActive(false);

        // GameWinManager ස්වයංක්‍රීයව සොයාගැනීම (Inspector එකෙන් දමා නැත්නම්)
        if (winManager == null)
        {
            winManager = FindObjectOfType<GameWinManager>();
        }
    }

    void Update()
    {
        if (isGameOver) return;

        // Camera
        Mouse mouse = Mouse.current;
        if (mouse != null && playerCamera != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue();
            float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        // Movement
        float moveVertical = 0f;
        float turn = 0f;
        bool jumpPressed = false;

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveVertical = 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveVertical = -1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) turn = -1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) turn = 1f;
            if (kb.spaceKey.wasPressedThisFrame) jumpPressed = true;
        }

        // Gravity + Jump
        if (controller.isGrounded)
        {
            if (velocity.y < 0) velocity.y = -2f;
            if (jumpPressed) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        Vector3 move = transform.forward * moveVertical * speed;
        controller.Move((move + new Vector3(0, velocity.y, 0)) * Time.deltaTime);
        transform.Rotate(0, turn * rotationSpeed * Time.deltaTime, 0);

        // Animation
        if (anim != null)
        {
            anim.SetBool("isWalking", moveVertical != 0f);
        }

        // Door Check
        CheckDoor();

        // Marks
        PlaceOrCollectMark();
    }

    void CheckDoor()
    {
        if (doubleDoorController == null || isDoorOpening) return;

        float distance = Vector3.Distance(transform.position, doubleDoorController.transform.position);
        isNearDoor = distance <= doorDetectDistance;

        if (hasKey && isNearDoor)
        {
            if (pressEText != null)
                pressEText.SetActive(true);

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.eKey.wasPressedThisFrame)
            {
                isDoorOpening = true;

                if (pressEText != null)
                    pressEText.SetActive(false);

                // දොරවල් වල Colliders අක්‍රීය කිරීම
                Collider[] doorCols = doubleDoorController.GetComponentsInChildren<Collider>();
                foreach (var col in doorCols)
                {
                    col.enabled = false;
                }

                // Double Door ස්ක්‍රිප්ට් එක මඟින් දොර විවෘත කිරීම ඇරඹීම
                doubleDoorController.OpenDoor();

                // දොර ඇරුණු පසු තත්පර 2කින් ජයග්‍රහණ තිරය පෙන්වීම
                Invoke("ShowCongratulationsAndGameOver", 2f);
            }
        }
        else
        {
            if (pressEText != null)
                pressEText.SetActive(false);
        }
    }

    void PlaceOrCollectMark()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.fKey.wasPressedThisFrame)
        {
            // 1. Collect nearby mark
            Collider[] hits = Physics.OverlapSphere(transform.position, collectDistance);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Mark"))
                {
                    Destroy(hit.gameObject);
                    marksCount++;
                    return;
                }
            }

            // 2. Place new mark
            if (marksCount > 0 && playerCamera != null)
            {
                Vector3 rayOrigin = playerCamera.position + playerCamera.forward * 0.6f;
                Ray ray = new Ray(rayOrigin, playerCamera.forward);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, placeDistance))
                {
                    if (hit.collider.CompareTag("Wall") || hit.collider.CompareTag("Floor"))
                    {
                        Vector3 placePos = hit.point + hit.normal * 0.05f;
                        Quaternion rot = Quaternion.LookRotation(-hit.normal) * Quaternion.Euler(0, 0, -90);

                        Instantiate(markPrefab, placePos, rot);
                        marksCount--;
                    }
                }
            }
        }
    }

    void ShowCongratulationsAndGameOver()
    {
        isGameOver = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // UI Toolkit මඟින් සෑදූ Victory Screen එක පෙන්වීම
        if (winManager != null)
        {
            winManager.ShowVictoryScreen();
        }

        if (controller != null)
            controller.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            hasKey = true;
            Destroy(other.gameObject);

            if (keyCollectedText != null)
            {
                keyCollectedText.SetActive(true);
                Invoke("HideKeyText", 3f);
            }
        }
    }

    void HideKeyText()
    {
        if (keyCollectedText != null)
            keyCollectedText.SetActive(false);
    }
}