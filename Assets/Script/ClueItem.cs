using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class ClueItem : MonoBehaviour
{
    public Transform player;
    public TMP_Text messageText;
    [TextArea] public string memory;
    public float reach = 3f;
    public float showTime = 5f;

    public bool found;
    Renderer rend;

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();
    }

    void Update()
    {
        if (player == null) return;

        Vector3 d = rend.bounds.center - player.position;
        d.y = 0;

        if (d.magnitude < reach && Keyboard.current.eKey.wasPressedThisFrame)
        {
            StopAllCoroutines();
            StartCoroutine(ShowMemory());
        }
    }

    IEnumerator ShowMemory()
    {
        found = true;
        if (messageText == null)
        {
            Debug.LogError("ClueItem: Message Text box is empty on " + name);
            yield break;
        }

        messageText.text = memory;
        yield return new WaitForSeconds(showTime);
        if (messageText.text == memory)
            messageText.text = "";
    }
}