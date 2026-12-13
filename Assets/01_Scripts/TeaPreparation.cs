using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeaPreparation : MonoBehaviour, IInteractable, IInteractionAvailability
{
    private enum TeaAction
    {
        Kettle,
        Cup,
        Tea,
        TakeCup
    }

    [Header("Квест")]
    [SerializeField] private string requiredQuest = "Приготовить чай";
    [SerializeField] private string nextQuest = "Выйти из квартиры";
    [SerializeField] private float nextQuestDelay = 1.2f;

    [Header("Спрайты мини-игры")]
    [SerializeField] private Sprite kettleSprite;
    [SerializeField] private Sprite emptyCupSprite;
    [SerializeField] private Sprite teaSprite;
    [SerializeField] private Sprite finishedCupSprite;

    [Header("Текст")]
    [TextArea(2, 5)]
    [SerializeField] private string completedThought = "Чай готов. Почти подвиг, если не вспоминать, что это просто горячая вода с листом.";
    [TextArea(2, 5)]
    [SerializeField] private string blockedThought = "Сейчас не до чая. Сначала нужно закончить текущее дело.";

    private readonly TeaAction[] recipe =
    {
        TeaAction.Kettle,
        TeaAction.Cup,
        TeaAction.Tea,
        TeaAction.Kettle,
        TeaAction.TakeCup
    };

    private readonly string[] stepTexts =
    {
        "Вскипятить воду",
        "Поставить пустую кружку",
        "Добавить чай",
        "Залить кипятком",
        "Забрать готовый чай"
    };

    private GameObject minigameRoot;
    private TMP_Text hintText;
    private TMP_Text stepText;
    private Image cupPreview;
    private Image teaPreview;
    private Button kettleButton;
    private Button cupButton;
    private Button teaButton;
    private Button takeCupButton;

    private int currentStep;
    private bool completed;
    private bool isOpen;

    public string GetPrompt() => completed ? "Осмотреть чай" : "Приготовить чай";
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        return !completed
               && !isOpen
               && QuestManager.Instance != null
               && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(completed ? completedThought : blockedThought);
            return;
        }

        OpenMinigame();
    }

    private void OpenMinigame()
    {
        if (isOpen)
            return;

        isOpen = true;
        currentStep = 0;
        EnsureEventSystem();
        BuildMinigame();
        RefreshMinigame();
    }

    private void BuildMinigame()
    {
        minigameRoot = new GameObject("TeaMinigameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = minigameRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = minigameRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform rootRect = minigameRoot.GetComponent<RectTransform>();
        Stretch(rootRect);

        Image dim = CreateImage("Dim", minigameRoot.transform, null, new Color(0.02f, 0.015f, 0.02f, 0.82f));
        Stretch(dim.rectTransform);

        Image window = CreateImage("TeaWindow", minigameRoot.transform, null, new Color(0.12f, 0.09f, 0.08f, 0.98f));
        SetRect(window.rectTransform, new Vector2(0f, 0f), new Vector2(760f, 460f));

        CreateText(window.transform, "Приготовить чай", 28, TextAlignmentOptions.Center, new Vector2(0f, 184f), new Vector2(700f, 42f));
        stepText = CreateText(window.transform, "", 19, TextAlignmentOptions.Center, new Vector2(0f, 144f), new Vector2(700f, 34f));

        Image counter = CreateImage("CupPreview", window.transform, null, new Color(0.19f, 0.14f, 0.12f, 1f));
        SetRect(counter.rectTransform, new Vector2(0f, 38f), new Vector2(250f, 170f));

        cupPreview = CreateImage("CupImage", counter.transform, emptyCupSprite, Color.white);
        SetRect(cupPreview.rectTransform, new Vector2(0f, 0f), new Vector2(116f, 116f));
        cupPreview.preserveAspect = true;

        teaPreview = CreateImage("TeaImage", counter.transform, teaSprite, new Color(1f, 1f, 1f, 0.92f));
        SetRect(teaPreview.rectTransform, new Vector2(26f, -20f), new Vector2(38f, 38f));
        teaPreview.preserveAspect = true;
        teaPreview.enabled = false;

        Transform actions = new GameObject("Actions", typeof(RectTransform), typeof(HorizontalLayoutGroup)).transform;
        actions.SetParent(window.transform, false);
        RectTransform actionsRect = actions.GetComponent<RectTransform>();
        SetRect(actionsRect, new Vector2(0f, -112f), new Vector2(660f, 112f));

        HorizontalLayoutGroup layout = actions.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 14f;
        layout.childForceExpandHeight = true;
        layout.childForceExpandWidth = true;

        kettleButton = CreateActionButton(actions, kettleSprite, "Чайник", () => TryAction(TeaAction.Kettle));
        cupButton = CreateActionButton(actions, emptyCupSprite, "Кружка", () => TryAction(TeaAction.Cup));
        teaButton = CreateActionButton(actions, teaSprite, "Чай", () => TryAction(TeaAction.Tea));
        takeCupButton = CreateActionButton(actions, finishedCupSprite != null ? finishedCupSprite : emptyCupSprite, "Забрать", () => TryAction(TeaAction.TakeCup));

        hintText = CreateText(window.transform, "", 18, TextAlignmentOptions.Center, new Vector2(0f, -194f), new Vector2(690f, 44f));

        Button closeButton = CreateWindowButton(window.transform, "X", new Vector2(344f, 198f), new Vector2(42f, 34f));
        closeButton.onClick.AddListener(CloseMinigame);
    }

    private void TryAction(TeaAction action)
    {
        TeaAction expected = recipe[Mathf.Clamp(currentStep, 0, recipe.Length - 1)];
        if (action != expected)
        {
            hintText.text = $"Сначала: {stepTexts[currentStep]}.";
            return;
        }

        currentStep++;

        if (currentStep >= recipe.Length)
        {
            CompleteTea();
            return;
        }

        RefreshMinigame();
    }

    private void RefreshMinigame()
    {
        stepText.text = $"Шаг {currentStep + 1}/{recipe.Length}: {stepTexts[currentStep]}";
        hintText.text = "Нажми на нужный предмет в правильном порядке.";

        teaPreview.enabled = currentStep >= 3;
        if (currentStep >= 4 && finishedCupSprite != null)
            cupPreview.sprite = finishedCupSprite;
        else if (emptyCupSprite != null)
            cupPreview.sprite = emptyCupSprite;

        SetButtonHighlight(kettleButton, recipe[currentStep] == TeaAction.Kettle);
        SetButtonHighlight(cupButton, recipe[currentStep] == TeaAction.Cup);
        SetButtonHighlight(teaButton, recipe[currentStep] == TeaAction.Tea);
        SetButtonHighlight(takeCupButton, recipe[currentStep] == TeaAction.TakeCup);
    }

    private void CompleteTea()
    {
        if (completed)
            return;

        completed = true;
        CloseMinigame();
        UIManager.Instance?.ShowThought(completedThought, 7f);
        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, nextQuestDelay);
    }

    private void CloseMinigame()
    {
        if (minigameRoot != null)
            Destroy(minigameRoot);

        minigameRoot = null;
        isOpen = false;
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null)
            return;

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = sprite == null ? color : Color.white;
        return image;
    }

    private static TMP_Text CreateText(Transform parent, string text, int size, TextAlignmentOptions alignment, Vector2 position, Vector2 sizeDelta)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        SetRect(rect, position, sizeDelta);

        TMP_Text label = go.GetComponent<TMP_Text>();
        label.text = text;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = new Color(0.92f, 0.86f, 0.77f, 1f);
        label.textWrappingMode = TextWrappingModes.Normal;
        return label;
    }

    private static Button CreateActionButton(Transform parent, Sprite sprite, string label, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);

        Image background = go.GetComponent<Image>();
        background.color = new Color(0.22f, 0.17f, 0.15f, 1f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(action);

        LayoutElement layout = go.GetComponent<LayoutElement>();
        layout.minWidth = 146f;
        layout.minHeight = 106f;

        Image item = CreateImage("Sprite", go.transform, sprite, new Color(0.35f, 0.29f, 0.25f, 1f));
        SetRect(item.rectTransform, new Vector2(0f, 16f), new Vector2(62f, 62f));
        item.preserveAspect = true;

        CreateText(go.transform, label, 15, TextAlignmentOptions.Center, new Vector2(0f, -36f), new Vector2(120f, 28f));
        return button;
    }

    private static Button CreateWindowButton(Transform parent, string label, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), position, size);

        Image image = go.GetComponent<Image>();
        image.color = new Color(0.24f, 0.18f, 0.17f, 1f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;

        CreateText(go.transform, label, 18, TextAlignmentOptions.Center, Vector2.zero, size);
        return button;
    }

    private static void SetButtonHighlight(Button button, bool active)
    {
        if (button == null || button.targetGraphic == null)
            return;

        button.targetGraphic.color = active
            ? new Color(0.43f, 0.31f, 0.18f, 1f)
            : new Color(0.22f, 0.17f, 0.15f, 1f);
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 sizeDelta)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = sizeDelta;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
