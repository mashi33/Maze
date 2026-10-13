using UnityEngine;

public class DoubleDoorController : MonoBehaviour
{
    public Transform leftDoor; 
    public Transform rightDoor; 

    private bool isOpen = false;

    
    private Quaternion leftClosedRotation;
    private Quaternion rightClosedRotation;
    private Quaternion leftOpenRotation;
    private Quaternion rightOpenRotation;

    public float openSpeed = 3.0f; 

    void Start()
    {
        if (leftDoor != null)
        {
            leftClosedRotation = leftDoor.localRotation;
            leftOpenRotation = leftClosedRotation * Quaternion.Euler(0, -90f, 0); 
        }

        if (rightDoor != null)
        {
            rightClosedRotation = rightDoor.localRotation;
            rightOpenRotation = rightClosedRotation * Quaternion.Euler(0, 90f, 0);  
        }
    }

    void Update()
    {
        if (isOpen)
        {
            if (leftDoor != null)
                leftDoor.localRotation = Quaternion.Slerp(leftDoor.localRotation, leftOpenRotation, Time.deltaTime * openSpeed);
            
            if (rightDoor != null)
                rightDoor.localRotation = Quaternion.Slerp(rightDoor.localRotation, rightOpenRotation, Time.deltaTime * openSpeed);
        }
    }

    
    public void OpenDoor()
    {
        isOpen = true;
    }
}