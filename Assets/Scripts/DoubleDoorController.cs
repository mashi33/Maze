using UnityEngine;

public class DoubleDoorController : MonoBehaviour
{
    public Transform leftDoor;  // වම් දොර පියන මෙහි Drag කරන්න
    public Transform rightDoor; // දකුණු දොර පියන මෙහි Drag කරන්න

    private bool isOpen = false;

    // දොරවල් විවෘත වන කෝණ (අවශ්‍ය පරිදි අංශු වෙනස් කරගත හැක)
    private Quaternion leftClosedRotation;
    private Quaternion rightClosedRotation;
    private Quaternion leftOpenRotation;
    private Quaternion rightOpenRotation;

    public float openSpeed = 3.0f; // දොර ඇරෙන වේගය

    void Start()
    {
        if (leftDoor != null)
        {
            leftClosedRotation = leftDoor.localRotation;
            leftOpenRotation = leftClosedRotation * Quaternion.Euler(0, -90f, 0); // වම් දොර වම් පැත්තට
        }

        if (rightDoor != null)
        {
            rightClosedRotation = rightDoor.localRotation;
            rightOpenRotation = rightClosedRotation * Quaternion.Euler(0, 90f, 0);  // දකුණු දොර දකුණු පැත්තට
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

    // දොර විවෘත කිරීමට Player ස්ක්‍රිප්ට් එකෙන් මෙම ශ්‍රිතය ක්‍රියාත්මක කරයි
    public void OpenDoor()
    {
        isOpen = true;
    }
}