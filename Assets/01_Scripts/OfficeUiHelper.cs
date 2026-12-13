using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class OfficeUiHelper
{
    public static GameObject CreateOverlayCanvas(string name, int sortingOrder = 1200)
    {
        GameObject root = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        return root;
    }

    public static Image CreateImage(string name, Transform parent, Color color, Sprite sprite = null)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
        }

        return image;
    }

    public static TMP_Text CreateText(Transform parent, string text, int size, TextAlignmentOptions alignment, Vector2 position, Vector2 sizeDelta, Color? color = null)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        SetRect(rect, position, sizeDelta);

        TMP_Text label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = color ?? new Color(0.86f, 0.88f, 0.92f, 1f);
        label.textWrappingMode = TextWrappingModes.Normal;
        label.raycastTarget = false;
        return label;
    }

    public static Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size, Color bg, out Image bgImage, Sprite sprite = null)
    {
        GameObject go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        bgImage = go.GetComponent<Image>();
        if (sprite != null)
        {
            bgImage.sprite = sprite;
            bgImage.type = Image.Type.Sliced;
            bgImage.color = Color.white;
        }
        else
        {
            bgImage.color = bg;
        }

        SetRect(go.GetComponent<RectTransform>(), position, size);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = bgImage;
        Color labelColor = sprite != null ? new Color(0.12f, 0.14f, 0.18f) : new Color(0.92f, 0.94f, 0.98f);
        TMP_Text btnLabel = CreateText(go.transform, label, 16, TextAlignmentOptions.Center, Vector2.zero, size - new Vector2(12f, 8f), labelColor);
        btnLabel.enableAutoSizing = true;
        btnLabel.fontSizeMin = 12;
        btnLabel.fontSizeMax = 16;
        return button;
    }

    public static void SetRect(RectTransform rect, Vector2 position, Vector2 sizeDelta)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = sizeDelta;
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static Sprite LoadPanelSprite() => OfficeSprites.DialogPanel5;

    public static Sprite LoadBusSprite() => OfficeSprites.Bus;

    /// <summary>Тёмная панель для текста + полоска DialogPanel_5 сверху (не на весь экран).</summary>
    public static RectTransform CreatePhonePanel(Transform parent, string title, out Image contentArea)
    {
        RectTransform root = new GameObject("PhonePanel", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(parent, false);
        SetRect(root, Vector2.zero, new Vector2(880f, 500f));

        Image bg = CreateImage("PanelBg", root, new Color(0.1f, 0.11f, 0.15f, 0.98f));
        Stretch(bg.rectTransform);

        Sprite accent = OfficeSprites.DialogPanel5;
        if (accent != null)
        {
            Image header = CreateImage("PanelAccent", root, Color.white, accent);
            header.preserveAspect = false;
            SetRect(header.rectTransform, new Vector2(0f, 218f), new Vector2(860f, 56f));
        }
        else
        {
            Image header = CreateImage("PanelHeader", root, new Color(0.22f, 0.26f, 0.34f, 1f));
            SetRect(header.rectTransform, new Vector2(0f, 218f), new Vector2(860f, 48f));
        }

        CreateText(root, title, 20, TextAlignmentOptions.Center, new Vector2(0f, 218f), new Vector2(800f, 40f), new Color(0.95f, 0.92f, 0.85f));

        contentArea = CreateImage("Content", root, new Color(0.14f, 0.16f, 0.21f, 1f));
        SetRect(contentArea.rectTransform, new Vector2(0f, -30f), new Vector2(820f, 380f));

        return root;
    }
}
