using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Add to GiftManager. Builds the wish panel when the app starts.
[RequireComponent(typeof(GiftWishOnline))]
public class WishPanel : MonoBehaviour
{
    public Transform introPanel;    // drag Coaching UI here

    void Awake()
    {
        var root = new GameObject("WishCanvas", typeof(RectTransform), typeof(Canvas));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        root.GetComponent<RectTransform>().sizeDelta = new Vector2(800, 500);
        root.transform.localScale = Vector3.one * 0.001f;

        var background = new GameObject("Background", typeof(RectTransform), typeof(Image));
        var card = Fill(background, root.transform, 0);
        background.GetComponent<Image>().color = new Color32(17, 29, 74, 235);

        var textObject = new GameObject("WishText", typeof(RectTransform), typeof(TextMeshProUGUI));
        Fill(textObject, background.transform, 40);
        var text = textObject.GetComponent<TextMeshProUGUI>();
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.enableAutoSizing = true;
        text.fontSizeMin = 24;
        text.fontSizeMax = 72;

        var palm = root.AddComponent<PalmPanel>();
        palm.card = card;
        palm.width = 0.2f;
        palm.height = 0.12f;
        palm.waitFor = introPanel;

        GetComponent<GiftWishOnline>().panelText = text;
    }

    static RectTransform Fill(GameObject child, Transform parent, float margin)
    {
        var rect = child.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(margin, margin);
        rect.offsetMax = new Vector2(-margin, -margin);
        return rect;
    }
}