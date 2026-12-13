using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Общий UI для главного меню и паузы.</summary>
public static class GameMenuUi
{
    public const int MenuSortOrder = 35000;

    private static readonly Color ButtonNormal = new Color(0.28f, 0.34f, 0.44f, 1f);
    private static readonly Color ButtonHighlight = new Color(0.38f, 0.48f, 0.62f, 1f);
    private static readonly Color ButtonPressed = new Color(0.2f, 0.26f, 0.36f, 1f);

    public static GameObject CreateMenuCanvas(string name)
    {
        GameObject root = OfficeUiHelper.CreateOverlayCanvas(name, MenuSortOrder);
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.pixelPerfect = false;

        GraphicRaycaster raycaster = root.GetComponent<GraphicRaycaster>();
        raycaster.ignoreReversedGraphics = true;
        return root;
    }

    public static Image CreateFullscreenImage(Transform parent, Sprite sprite, Color tint, bool raycast = false)
    {
        Image image = OfficeUiHelper.CreateImage("FullscreenImage", parent, tint, sprite);
        OfficeUiHelper.Stretch(image.rectTransform);
        image.preserveAspect = sprite != null;
        image.raycastTarget = raycast;
        return image;
    }

    public static Image CreateTintOverlay(Transform parent, Color color)
    {
        Image image = OfficeUiHelper.CreateImage("Tint", parent, color);
        OfficeUiHelper.Stretch(image.rectTransform);
        image.raycastTarget = false;
        return image;
    }

    public static RectTransform CreateMenuPanel(Transform parent, string title, Vector2 size)
    {
        RectTransform panel = new GameObject("MenuPanel", typeof(RectTransform), typeof(Image), typeof(Shadow))
            .GetComponent<RectTransform>();
        panel.SetParent(parent, false);
        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0.07f, 0.08f, 0.11f, 0.94f);
        bg.raycastTarget = true;
        OfficeUiHelper.SetRect(panel, Vector2.zero, size);

        Shadow shadow = panel.GetComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        shadow.effectDistance = new Vector2(4f, -4f);

        Image headerBar = OfficeUiHelper.CreateImage("HeaderBar", panel, new Color(0.22f, 0.32f, 0.48f, 0.95f));
        OfficeUiHelper.SetRect(headerBar.rectTransform, new Vector2(0f, size.y * 0.5f - 40f), new Vector2(size.x - 20f, 6f));
        headerBar.raycastTarget = false;

        TMP_Text titleText = OfficeUiHelper.CreateText(panel, title, 32, TextAlignmentOptions.Center,
            new Vector2(0f, size.y * 0.5f - 40f), new Vector2(size.x - 32f, 52f), new Color(0.95f, 0.96f, 0.99f));
        titleText.fontStyle = FontStyles.Bold;
        titleText.raycastTarget = false;

        Outline outline = titleText.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.55f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        return panel;
    }

    public static RectTransform CreatePanel(Transform parent, string title, Vector2 size) =>
        CreateMenuPanel(parent, title, size);

    public static Button CreateMenuButton(Transform parent, string label, Vector2 position, Vector2 size, Action onClick)
    {
        Button button = OfficeUiHelper.CreateButton(parent, label, position, size,
            ButtonNormal, out Image bgImage, null);
        bgImage.type = Image.Type.Simple;
        ConfigureButton(button, bgImage);

        Navigation nav = button.navigation;
        nav.mode = Navigation.Mode.None;
        button.navigation = nav;

        TMP_Text labelText = button.GetComponentInChildren<TMP_Text>();
        if (labelText != null)
        {
            labelText.raycastTarget = false;
            labelText.color = new Color(0.94f, 0.96f, 0.99f, 1f);
            labelText.fontSize = 20;
            labelText.fontStyle = FontStyles.Bold;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            if (onClick != null)
                onClick.Invoke();
        });

        return button;
    }

    private static void ConfigureButton(Button button, Image targetGraphic)
    {
        button.interactable = true;
        button.transition = Selectable.Transition.ColorTint;
        targetGraphic.raycastTarget = true;

        ColorBlock colors = button.colors;
        colors.normalColor = ButtonNormal;
        colors.highlightedColor = ButtonHighlight;
        colors.pressedColor = ButtonPressed;
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.55f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        button.colors = colors;
    }

    public static Slider CreateVolumeSlider(Transform parent, string label, float value, float y, Action<float> onChanged)
    {
        RectTransform panelRect = parent as RectTransform;
        float rowWidth = panelRect != null ? Mathf.Max(360f, panelRect.rect.width - 36f) : 460f;

        RectTransform row = new GameObject(label + "Row", typeof(RectTransform)).GetComponent<RectTransform>();
        row.SetParent(parent, false);
        OfficeUiHelper.SetRect(row, new Vector2(0f, y), new Vector2(rowWidth, 52f));

        GameObject labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGo.transform.SetParent(row, false);
        RectTransform labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 0f);
        labelRect.anchorMax = new Vector2(0.34f, 1f);
        labelRect.offsetMin = new Vector2(6f, 4f);
        labelRect.offsetMax = new Vector2(-4f, -4f);

        TMP_Text labelText = labelGo.GetComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = 15;
        labelText.alignment = TextAlignmentOptions.MidlineLeft;
        labelText.color = new Color(0.82f, 0.86f, 0.92f, 1f);
        labelText.raycastTarget = false;
        labelText.enableAutoSizing = true;
        labelText.fontSizeMin = 12;
        labelText.fontSizeMax = 15;
        labelText.overflowMode = TextOverflowModes.Ellipsis;

        GameObject sliderGo = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
        sliderGo.transform.SetParent(row, false);
        RectTransform sliderRect = sliderGo.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.36f, 0.18f);
        sliderRect.anchorMax = new Vector2(1f, 0.82f);
        sliderRect.offsetMin = new Vector2(0f, 0f);
        sliderRect.offsetMax = new Vector2(-6f, 0f);

        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(sliderGo.transform, false);
        Image bgImage = bgGo.GetComponent<Image>();
        bgImage.color = new Color(0.15f, 0.17f, 0.22f, 1f);
        bgImage.raycastTarget = true;
        OfficeUiHelper.Stretch(bgGo.GetComponent<RectTransform>());

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRect.offsetMin = new Vector2(8f, 0f);
        fillAreaRect.offsetMax = new Vector2(-8f, 0f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImage = fill.GetComponent<Image>();
        fillImage.color = new Color(0.35f, 0.55f, 0.78f, 1f);
        fillImage.raycastTarget = false;
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        OfficeUiHelper.Stretch(handleAreaRect);

        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(handleArea.transform, false);
        Image handleImage = handle.GetComponent<Image>();
        handleImage.color = new Color(0.9f, 0.92f, 0.96f, 1f);
        handleImage.raycastTarget = true;
        OfficeUiHelper.SetRect(handle.GetComponent<RectTransform>(), Vector2.zero, new Vector2(18f, 18f));

        Slider slider = sliderGo.GetComponent<Slider>();
        slider.fillRect = fillRect;
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = value;
        slider.interactable = true;
        slider.onValueChanged.AddListener(v => onChanged?.Invoke(v));

        return slider;
    }

    public static void EnsureEventSystem()
    {
        EventSystem eventSystem = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject esGo = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem = esGo.GetComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<StandaloneInputModule>() == null)
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();

        eventSystem.sendNavigationEvents = false;
        eventSystem.SetSelectedGameObject(null);
    }
}
