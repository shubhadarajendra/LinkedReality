using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GiftWishOnline : MonoBehaviour
{
    public XRSimpleInteractable[] boxes;   // 0 = red, 1 = yellow, 2 = green
    public TMP_Text panelText;
    public string databaseUrl;             // no slash at the end
    public string roomCode;                // same as in your phone link

    [System.Serializable]
    class Wish { public int box; public string msg; public long id; }

    Wish current;

    void Start()
    {
        for (int i = 0; i < boxes.Length; i++)
        {
            int index = i;
            boxes[i].selectEntered.AddListener(_ => Guess(index));
        }
        ResetBoxes();
        panelText.richText = false;
        panelText.text = "Waiting for your wish...";
        StartCoroutine(Poll());
    }

    IEnumerator Poll()
    {
        var url = $"{databaseUrl}/rooms/{roomCode}.json";
        while (true)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                request.timeout = 10;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                    Debug.LogWarning("Wish check failed: " + request.error);
                else if (request.downloadHandler.text != "null")
                {
                    var wish = JsonUtility.FromJson<Wish>(request.downloadHandler.text);
                    if (current == null || wish.id != current.id)
                    {
                        current = wish;
                        ResetBoxes();
                        panelText.text = "A wish is hidden! Which box is it in?";
                    }
                }
            }
            yield return new WaitForSeconds(2f);
        }
    }

    void ResetBoxes()
    {
        foreach (var b in boxes)
        {
            var anim = b.GetComponentInChildren<Animator>();
            if (!anim) continue;
            anim.enabled = true;
            anim.Rebind();
            anim.Update(0f);
            anim.enabled = false;
        }
    }
#if UNITY_EDITOR
    void Update()
    {
        var keys = UnityEngine.InputSystem.Keyboard.current;
        if (keys == null) return;
        if (keys.bKey.wasPressedThisFrame) FindFirstObjectByType<GiftsOnFloor>().ShowGifts();
        if (keys.digit1Key.wasPressedThisFrame) Guess(0);   // red
        if (keys.digit2Key.wasPressedThisFrame) Guess(1);   // yellow
        if (keys.digit3Key.wasPressedThisFrame) Guess(2);   // green
    }
#endif

    void Guess(int i)
    {
        var anim = boxes[i].GetComponentInChildren<Animator>();
        if (anim)
        {
            anim.enabled = true;
            anim.Play(0, 0, 0f);
        }

        if (current == null) panelText.text = "No wish yet. Please wait.";
        else if (i != current.box) panelText.text = "Not this one. Try again!";
        else panelText.text = "Happy New Year 2027!\n\n" + current.msg;
    }
}