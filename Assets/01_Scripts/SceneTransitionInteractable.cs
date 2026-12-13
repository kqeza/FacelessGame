using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransitionInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [Header("Переход")]
    [SerializeField] private string requiredQuest = "Выйти из квартиры";
    [SerializeField] private string prompt = "Выйти";
    [SerializeField] private string targetSceneName = "02_Office";
    [SerializeField] private float delayBeforeLoad = 0.4f;

    [Header("Катсцена")]
    [SerializeField] private bool playApartmentExitCutscene = true;
    [SerializeField] private string nextQuestAfterCutscene = "Включить компьютер";
    [SerializeField] private Sprite busSpriteOverride;
    [SerializeField] private Vector2 busDisplaySize = new Vector2(480f, 180f);

    [Header("Если следующая сцена еще не готова")]
    [SerializeField] private string fallbackNextQuest = "Включить компьютер";

    [TextArea(2, 5)]
    [SerializeField] private string blockedThought = "Сначала нужно выполнить текущий квест.";

    private bool isTransitioning;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        return !isTransitioning
               && QuestManager.Instance != null
               && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(blockedThought);
            return;
        }

        QuestManager.Instance?.CompleteAndHideQuest(requiredQuest);

        if (playApartmentExitCutscene)
            StartCoroutine(PlayCommuteCutscene());
        else if (!string.IsNullOrEmpty(targetSceneName))
            StartCoroutine(LoadSceneAfterDelay());
        else if (!string.IsNullOrEmpty(fallbackNextQuest))
            QuestManager.Instance?.ShowQuest(fallbackNextQuest);
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        isTransitioning = true;
        SceneFadeTransition.BeginLoadScene(targetSceneName);
        isTransitioning = false;
        yield break;
    }

    private IEnumerator PlayCommuteCutscene()
    {
        isTransitioning = true;
        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        GameObject root = BuildCutsceneRoot(out RectTransform bus, out RectTransform tower, out TMP_Text caption);
        Vector2 rideStart = new Vector2(-650f, -140f);
        Vector2 rideEnd = new Vector2(420f, -140f);

        bus.anchoredPosition = rideStart;
        tower.gameObject.SetActive(false);

        caption.text = "Трамвай №7 подъезжает. Она садится и едет на работу.";
        yield return Move(bus, rideStart, new Vector2(-220f, -140f), 1.1f);
        yield return WaitForClickOrTime(0.8f);

        caption.text = "За окном — серый город. Ещё один день на «Сибирь-Металл».";
        yield return Move(bus, bus.anchoredPosition, new Vector2(120f, -140f), 1.4f);
        yield return WaitForClickOrTime(0.7f);

        tower.gameObject.SetActive(true);
        caption.text = "Впереди — офисное здание «Сибирь-Металл».";
        yield return Move(bus, bus.anchoredPosition, rideEnd, 1.1f);
        yield return WaitForClickOrTime(0.6f);

        Time.timeScale = previousTimeScale;

        if (!string.IsNullOrEmpty(targetSceneName))
        {
            Image fade = OfficeUiHelper.CreateImage("FadeToBlack", root.transform, Color.black);
            OfficeUiHelper.Stretch(fade.rectTransform);
            fade.color = Color.black;
            yield return null;

            SceneFadeTransition.BeginLoadScene(targetSceneName);
            Destroy(root);
        }
        else
        {
            Destroy(root);
            QuestManager.Instance?.ShowQuest(nextQuestAfterCutscene);
        }

        isTransitioning = false;
    }

    private GameObject BuildCutsceneRoot(out RectTransform bus, out RectTransform tower, out TMP_Text caption)
    {
        GameObject root = new GameObject("CommuteCutsceneCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1100;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        Stretch(root.GetComponent<RectTransform>());

        Image bg = CreateImage("BG", root.transform, new Color(0.04f, 0.045f, 0.06f, 1f));
        Stretch(bg.rectTransform);

        Image road = CreateImage("Road", root.transform, new Color(0.1f, 0.095f, 0.09f, 1f));
        SetRect(road.rectTransform, new Vector2(0f, -220f), new Vector2(1280f, 160f));

        tower = BuildTower(root.transform);
        bus = BuildBus(root.transform);

        Image captionPanel = CreateImage("Caption", root.transform, new Color(0f, 0f, 0f, 0.88f));
        SetRect(captionPanel.rectTransform, new Vector2(0f, -290f), new Vector2(900f, 72f));
        caption = CreateText(captionPanel.transform, "", 20, TextAlignmentOptions.Center, Vector2.zero, new Vector2(860f, 56f));

        return root;
    }

    private RectTransform BuildBus(Transform parent)
    {
        Sprite busSprite = busSpriteOverride ?? OfficeSprites.Bus;

        GameObject container = new GameObject("Bus", typeof(RectTransform));
        container.transform.SetParent(parent, false);
        RectTransform rect = container.GetComponent<RectTransform>();

        float width = busDisplaySize.x;
        float height = busDisplaySize.y;
        if (busSprite != null)
        {
            float aspect = busSprite.rect.height / Mathf.Max(1f, busSprite.rect.width);
            height = width * aspect;
        }

        SetRect(rect, Vector2.zero, new Vector2(width, height));

        Image body = CreateImage("Body", rect, busSprite != null ? Color.white : new Color(0.75f, 0.6f, 0.22f, 1f));
        body.sprite = busSprite;
        body.preserveAspect = true;
        Stretch(body.rectTransform);

        return rect;
    }
    private static RectTransform BuildTower(Transform parent)
    {
        GameObject go = new GameObject("Tower", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform root = go.GetComponent<RectTransform>();
        SetRect(root, new Vector2(320f, 30f), new Vector2(200f, 460f));

        Image body = CreateImage("Body", root, new Color(0.07f, 0.065f, 0.09f, 1f));
        Stretch(body.rectTransform);

        for (int y = 0; y < 12; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                bool lit = (x + y) % 3 != 0;
                Image win = CreateImage($"W{x}{y}", body.transform, lit ? new Color(0.4f, 0.78f, 0.95f, 0.85f) : new Color(0.14f, 0.16f, 0.22f, 1f));
                SetRect(win.rectTransform, new Vector2(-66f + x * 44f, -175f + y * 30f), new Vector2(34f, 24f));
            }
        }

        CreateText(body.transform, "СИБИРЬ-МЕТАЛЛ", 13, TextAlignmentOptions.Top, new Vector2(0f, 195f), new Vector2(180f, 24f), new Color(0.95f, 0.35f, 0.42f, 1f));
        return root;
    }

    private static IEnumerator WaitForClickOrTime(float timeout)
    {
        float elapsed = 0f;
        while (elapsed < timeout)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E))
                yield break;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private static IEnumerator Move(RectTransform rect, Vector2 from, Vector2 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);
            rect.anchoredPosition = Vector2.Lerp(from, to, t);
            yield return null;
        }

        rect.anchoredPosition = to;
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static TMP_Text CreateText(Transform parent, string text, int size, TextAlignmentOptions alignment, Vector2 position, Vector2 sizeDelta, Color? color = null)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        SetRect(rect, position, sizeDelta);

        TMP_Text label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = color ?? new Color(0.92f, 0.9f, 0.86f, 1f);
        label.raycastTarget = false;
        return label;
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
