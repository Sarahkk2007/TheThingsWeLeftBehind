using UnityEngine;
using UnityEngine.InputSystem;

namespace DoorScript
{
    [RequireComponent(typeof(AudioSource))]
    public class Door : MonoBehaviour
    {
        public bool open;
        public float smooth = 1.0f;
        public float openAngle = -90.0f;
        public AudioSource asource;
        public AudioClip openDoor, closeDoor;
        public Transform player;
        public float reach = 4f;

        Quaternion closedRot;
        Quaternion openRot;
        Renderer rend;

        void Start()
        {
            asource = GetComponent<AudioSource>();
            rend = GetComponent<Renderer>();
            closedRot = transform.localRotation;
            openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
        }

        void Update()
        {
            if (player != null
                && FlatDistance() < reach
                && Keyboard.current.eKey.wasPressedThisFrame)
                OpenDoor();

            Quaternion target = open ? openRot : closedRot;
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * 5 * smooth);
        }

        float FlatDistance()
        {
            Vector3 d = rend.bounds.center - player.position;
            d.y = 0;
            return d.magnitude;
        }

        public void OpenDoor()
        {
            open = !open;
            asource.clip = open ? openDoor : closeDoor;
            asource.Play();
        }
    }
}
