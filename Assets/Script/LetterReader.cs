using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LetterReader : MonoBehaviour
{
    public Transform player;
    public GameObject letterPanel;
    public TMP_Text letterText;
    [TextArea(5, 20)] public string letter;
    public float reach = 10f;

    Renderer rend;
    bool open;

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();
        letterPanel.SetActive(false);
    }

    void Update()
    {
        if (player == null || letterPanel == null) return;

        Vector3 d = rend.bounds.center - player.position;
        d.y = 0;
        bool near = d.magnitude < reach;

        if (open && !near)
        {
            open = false;
            letterPanel.SetActive(false);
        }

        if (near && Keyboard.current.eKey.wasPressedThisFrame)
        {
            open = !open;
            if (open && letterText != null) letterText.text = letter;
            letterPanel.SetActive(open);
        }
    }
}