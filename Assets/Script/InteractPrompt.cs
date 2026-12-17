using UnityEngine;
using TMPro;

public class InteractPrompt : MonoBehaviour
{
    public Transform player;
    public TMP_Text promptText;
    public string message = "Press E to select";
    public float reach = 6f;

    static InteractPrompt current;
    float dist;
    Renderer rend;

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();
    }

    void Update()
    {
        if (player == null || promptText == null) return;

        Vector3 c = rend != null ? rend.bounds.center : transform.position;
        Vector3 d = c - player.position;
        d.y = 0;
        dist = d.magnitude;
        bool near = dist < reach;

        if (near && (current == null || current == this || dist < current.dist)) current = this;
        if (!near && current == this) current = null;

        if (current == this) promptText.text = message;
        else if (current == null) promptText.text = "";
    }
}