using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A small yellow sticky note that slides in at the right edge of the screen the first time the player picks up
// each kind of item: the item's picture, its name and its story in one or two lines. It stays clear of the
// alerts, toasts and captions, waits its turn if two pickups come close together, and hides while paused.
public class ItemNote : MonoBehaviour
{
    const float W = 292f, H = 84f;          // size of the note (reference pixels)
    const float RightGap = 18f, Top = 372f; // well below the clock (top right), above the heartbeat (bottom right)
    const float Stay = 5f, SlideTime = 0.3f;

    static ItemNote instance;

    struct Entry { public Sprite icon; public string name, text; }
    readonly Queue<Entry> queue = new Queue<Entry>();

    RectTransform note;
    Image icon;
    TextMeshProUGUI title, body;
    CanvasGroup group;
    float shownAt = -1f;
    Vector2 home;

    public static void Show(Sprite icon, string name, string text)
    {
        if (instance == null)
        {
            GameObject go = new GameObject("Item Note");
            instance = go.AddComponent<ItemNote>();
            instance.Build();
        }
        instance.queue.Enqueue(new Entry { icon = icon, name = name, text = text });
    }

    void OnDestroy() { if (instance == this) instance = null; }

    void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 88;
        PaperUI.Scaler(gameObject.AddComponent<CanvasScaler>());
        group = gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        RectTransform screen = PaperUI.Rect("Screen", transform);
        PaperUI.Stretch(screen);

        // the note itself, anchored to the right edge
        note = PaperUI.Rect("Note", screen);
        note.anchorMin = note.anchorMax = new Vector2(1f, 1f);
        note.pivot = new Vector2(1f, 1f);
        note.sizeDelta = new Vector2(W, H);
        home = new Vector2(-RightGap, -Top);
        note.anchoredPosition = home + new Vector2(W + 40f, 0f);

        PaperShape paper = PaperUI.Torn(note, "Paper", PaperUI.Hex("fbefb0"), new[] {
            new Vector2(0f, 0f), new Vector2(1f, 0.01f), new Vector2(0.996f, 0.8f), new Vector2(0.93f, 1f), new Vector2(0.006f, 0.99f) });
        paper.shadow = true; paper.shadowOffset = new Vector2(3f, -4f); paper.shadowColor = new Color(0f, 0f, 0f, 0.4f);
        paper.edgeColor = PaperUI.Hex("e6d27a"); paper.Refresh();
        PaperUI.Stretch(paper.rectTransform);

        Image glue = PaperUI.Img(note, "Glue Strip", null, new Color(0.89f, 0.80f, 0.42f, 0.35f));
        PaperUI.Place(glue.rectTransform, 0, 0, W, 9);

        PaperShape curl = PaperUI.Torn(note, "Curl", PaperUI.Hex("ead77f"), new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f) });
        curl.shadow = true; curl.shadowOffset = new Vector2(-2f, -2f); curl.shadowColor = new Color(0.25f, 0.2f, 0.05f, 0.35f); curl.Refresh();
        RectTransform cr = curl.rectTransform;
        cr.anchorMin = new Vector2(0.93f, 0f); cr.anchorMax = new Vector2(1f, 0.2f); cr.offsetMin = cr.offsetMax = Vector2.zero;

        icon = PaperUI.Img(note, "Icon", null);
        icon.preserveAspect = true;
        PaperUI.Place(icon.rectTransform, 12, 18, 50, 50);

        title = PaperUI.Text(note, "Name", "", 16f, PaperUI.Hex("c8171f"), true, TextAlignmentOptions.TopLeft);
        title.font = PaperUI.Title;
        body = PaperUI.Text(note, "Story", "", 13f, PaperUI.Hex("2b2427"), false, TextAlignmentOptions.TopLeft);
        body.textWrappingMode = TextWrappingModes.Normal;
        body.enableAutoSizing = true; body.fontSizeMin = 11f; body.fontSizeMax = 13.5f;

        PaperUI.Rotate(note, -1.5f);
        // tilting moves the pivot to the middle: place the note by its top-right corner all the same
        home = new Vector2(-RightGap - W * (1f - note.pivot.x), -Top - H * (1f - note.pivot.y));
        note.anchoredPosition = home + new Vector2(W + 40f, 0f);
    }

    void Lay(bool hasIcon)
    {
        float x = hasIcon ? 70f : 16f;
        PaperUI.Place(title.rectTransform, x, 13, W - x - 14f, 20);
        PaperUI.Place(body.rectTransform, x, 33, W - x - 18f, 42);
    }

    void Update()
    {
        group.alpha = PauseMenu.IsOpen ? 0f : 1f;

        // next note in line
        if (shownAt < 0f)
        {
            if (queue.Count == 0) return;
            Entry e = queue.Dequeue();
            icon.sprite = e.icon;
            icon.gameObject.SetActive(e.icon != null);
            title.text = e.name;
            body.text = e.text;
            Lay(e.icon != null);
            shownAt = Time.unscaledTime;
        }

        // slide in, stay, slide back out (real time, so it also works while the house is frozen)
        float t = Time.unscaledTime - shownAt;
        float k;
        if (t < SlideTime) k = PaperUI.EaseOut(t / SlideTime);
        else if (t < SlideTime + Stay) k = 1f;
        else if (t < SlideTime * 2f + Stay) k = 1f - Mathf.SmoothStep(0f, 1f, (t - SlideTime - Stay) / SlideTime);
        else { k = 0f; shownAt = -1f; }
        note.anchoredPosition = home + new Vector2((1f - k) * (W + 40f), 0f);
    }
}
