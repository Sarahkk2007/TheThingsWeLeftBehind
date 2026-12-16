using UnityEngine;
using UnityEngine.InputSystem;

public class DoorOpener : MonoBehaviour
{
    public Transform player;
    public float openAngle = 90f;
    public float speed = 3f;
    public float reach = 2.5f;

    bool open;
    Quaternion closedRot;
    Quaternion openRot;

    void Start()
    {
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        if (Vector3.Distance(player.position, transform.position) < reach
            && Keyboard.current.eKey.wasPressedThisFrame)
            open = !open;

        Quaternion target = open ? openRot : closedRot;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, speed * Time.deltaTime);
    }
}