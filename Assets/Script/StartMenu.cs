using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject menu;
    public FirstPersonController player;

    void Start()
    {
        menu.SetActive(true);
        player.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        menu.SetActive(false);
        player.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}