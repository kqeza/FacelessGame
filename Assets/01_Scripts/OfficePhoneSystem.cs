using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OfficePhoneSystem : MonoBehaviour
{
    private struct CallDefinition
    {
        public string Title;
        public string Dialogue;
        public float PauseBeforeRecord;
        public float RecordWindow;
        public bool AutoRecord;
        public string ThoughtBefore;
        public string ThoughtSuccess;
        public string ThoughtFail;
        public string SmsSuccess;
        public string SmsFail;
    }

    private struct RecordMinigameUi
    {
        public GameObject Root;
        public Image Track;
        public Image SweetZone;
        public Image Cursor;
        public TMP_Text Hint;
        public Button RecordButton;
        public TMP_Text Status;
    }

    [SerializeField] private string nextQuestAfterCalls = "Заполнить номенклатуру";
    [SerializeField] private float questDelay = 1f;
    [SerializeField] private float sweetZoneWidth = 0.22f;

    private bool isRunning;
    private GameObject uiRoot;
    private OfficeDeskPhoneInteractable phoneInteractable;

    private void Awake()
    {
        phoneInteractable = FindFirstObjectByType<OfficeDeskPhoneInteractable>();
    }

    public void BeginCallSequence()
    {
        if (isRunning) return;
        StartCoroutine(RunAllCalls());
    }

    private IEnumerator RunAllCalls()
    {
        isRunning = true;
        OfficePlayerLock.Lock();

        CallDefinition[] calls = BuildCalls();
        int successCount = 0;

        for (int i = 0; i < calls.Length; i++)
        {
            bool success = false;
            yield return RunSingleCall(calls[i], result => success = result);
            if (success) successCount++;
            if (i < calls.Length - 1)
                yield return new WaitForSecondsRealtime(0.4f);
        }

        DestroyUi();
        OfficePlayerLock.Unlock();

        UIManager.Instance?.ShowThought(
            successCount >= 2
                ? "Три звонка позади. Марина, наверное, ещё не уволила меня. Пока."
                : "Три звонка. Три провала. Зато честно.",
            5f);

        phoneInteractable?.MarkCallsFinished();
        QuestManager.Instance?.CompleteAndShowQuest("Ответить на звонки", nextQuestAfterCalls, questDelay);
        isRunning = false;
    }

    private IEnumerator RunSingleCall(CallDefinition call, System.Action<bool> onComplete)
    {
        if (!string.IsNullOrEmpty(call.ThoughtBefore))
            UIManager.Instance?.ShowThought(call.ThoughtBefore, call.AutoRecord ? 2f : 3.5f);

        yield return new WaitForSecondsRealtime(call.AutoRecord ? 0.4f : 0.7f);

        BuildPhoneUi(out TMP_Text callerText, out TMP_Text dialogueText, out RecordMinigameUi mini);

        callerText.text = call.Title;
        dialogueText.text = call.Dialogue;
        mini.Hint.text = call.AutoRecord ? "Автоматическая запись..." : "Когда ползунок в ЗЕЛЁНОЙ зоне — жми ЗАПИСАТЬ или ПРОБЕЛ";
        mini.Status.text = call.AutoRecord ? "Ожидание..." : "Слушаю...";

        yield return new WaitForSecondsRealtime(call.PauseBeforeRecord);

        bool success = false;
        if (call.AutoRecord)
            yield return RunAutoRecordMinigame(mini, call.RecordWindow, r => success = r);
        else
            yield return RunTimingRecordMinigame(mini, call.RecordWindow, r => success = r);

        mini.Status.text = success ? "Записано!" : "Пропущено...";
        mini.Status.color = success ? new Color(0.4f, 0.95f, 0.5f) : new Color(0.95f, 0.4f, 0.4f);
        yield return new WaitForSecondsRealtime(0.8f);

        DestroyUi();

        UIManager.Instance?.ShowThought(success ? call.ThoughtSuccess : call.ThoughtFail, 4f);
        yield return new WaitForSecondsRealtime(1f);
        yield return ShowSmsAndWait(success ? call.SmsSuccess : call.SmsFail);

        onComplete?.Invoke(success);
    }

    private IEnumerator RunAutoRecordMinigame(RecordMinigameUi mini, float duration, System.Action<bool> onDone)
    {
        mini.SweetZone.gameObject.SetActive(true);
        mini.SweetZone.color = new Color(0.25f, 0.85f, 0.4f, 0.9f);
        StretchSweetZone(mini.SweetZone, 0.15f, 0.85f);
        mini.Cursor.gameObject.SetActive(true);
        mini.Status.text = "Автозапись...";

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            SetCursorPosition(mini.Cursor, t);
            mini.Cursor.color = new Color(1f, 0.9f, 0.3f, 1f);
            yield return null;
        }

        onDone?.Invoke(true);
    }

    private IEnumerator RunTimingRecordMinigame(RecordMinigameUi mini, float windowDuration, System.Action<bool> onDone)
    {
        float sweetStart = Random.Range(0.35f, 0.72f - sweetZoneWidth);
        float sweetEnd = sweetStart + sweetZoneWidth;

        mini.SweetZone.gameObject.SetActive(true);
        StretchSweetZone(mini.SweetZone, sweetStart, sweetEnd);
        mini.SweetZone.color = new Color(0.2f, 0.88f, 0.42f, 0.85f);
        mini.Cursor.gameObject.SetActive(true);
        mini.Status.text = "ЖМИ В ЗЕЛЁНОЙ ЗОНЕ!";
        mini.Status.color = new Color(1f, 0.85f, 0.35f);

        float elapsed = 0f;
        bool pressed = false;
        bool pressedInZone = false;

        void OnPress()
        {
            if (pressed)
                return;

            pressed = true;
            float t = Mathf.Clamp01(elapsed / windowDuration);
            pressedInZone = t >= sweetStart && t <= sweetEnd;
        }

        mini.RecordButton.onClick.AddListener(OnPress);

        while (elapsed < windowDuration && !pressed)
        {
            if (Input.GetKeyDown(KeyCode.Space))
                OnPress();

            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / windowDuration;
            SetCursorPosition(mini.Cursor, t);

            bool inZone = t >= sweetStart && t <= sweetEnd;
            mini.Cursor.color = inZone ? new Color(1f, 0.95f, 0.2f) : new Color(0.95f, 0.35f, 0.35f);
            mini.SweetZone.color = inZone
                ? new Color(0.35f, 1f, 0.5f, 0.95f)
                : new Color(0.2f, 0.75f, 0.38f, 0.75f);

            yield return null;
        }

        mini.RecordButton.onClick.RemoveListener(OnPress);
        onDone?.Invoke(pressedInZone);
    }

    private static void StretchSweetZone(Image zone, float startNorm, float endNorm)
    {
        RectTransform rt = zone.rectTransform;
        rt.anchorMin = new Vector2(startNorm, 0f);
        rt.anchorMax = new Vector2(endNorm, 1f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
    }

    private static void SetCursorPosition(Image cursor, float normalized)
    {
        RectTransform rt = cursor.rectTransform;
        RectTransform parent = rt.parent as RectTransform;
        if (parent == null) return;

        float w = parent.rect.width;
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(normalized * w, 0f);
        rt.sizeDelta = new Vector2(14f, -4f);
    }

    private IEnumerator ShowSmsAndWait(string message)
    {
        uiRoot = OfficeUiHelper.CreateOverlayCanvas("OfficeSmsCanvas", 1250);
        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", uiRoot.transform, new Color(0f, 0f, 0f, 0.45f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(uiRoot.transform, "SMS", out Image content);
        OfficeUiHelper.SetRect(panel, new Vector2(0f, -220f), new Vector2(520f, 200f));

        OfficeUiHelper.CreateText(content.transform, "От: Нач_Марина", 17, TextAlignmentOptions.TopLeft, new Vector2(0f, 60f), new Vector2(460f, 28f), new Color(0.75f, 0.78f, 0.85f));
        OfficeUiHelper.CreateText(content.transform, message, 18, TextAlignmentOptions.TopLeft, new Vector2(0f, -10f), new Vector2(460f, 100f), new Color(0.92f, 0.93f, 0.96f));

        yield return new WaitForSecondsRealtime(1.6f);
        DestroyUi();
    }

    private void BuildPhoneUi(out TMP_Text callerText, out TMP_Text dialogueText, out RecordMinigameUi mini)
    {
        DestroyUi();
        uiRoot = OfficeUiHelper.CreateOverlayCanvas("OfficePhoneCanvas", 1220);

        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", uiRoot.transform, new Color(0f, 0f, 0f, 0.72f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(uiRoot.transform, "ТЕЛЕФОН — ЗАПИСЬ", out Image content);

        callerText = OfficeUiHelper.CreateText(content.transform, "", 22, TextAlignmentOptions.TopLeft, new Vector2(0f, 150f), new Vector2(760f, 32f), new Color(1f, 0.72f, 0.38f));
        dialogueText = OfficeUiHelper.CreateText(content.transform, "", 18, TextAlignmentOptions.TopLeft, new Vector2(0f, -20f), new Vector2(760f, 200f), new Color(0.92f, 0.94f, 0.98f));

        mini = BuildRecordMinigame(content.transform);
    }

    private static RecordMinigameUi BuildRecordMinigame(Transform parent)
    {
        RecordMinigameUi ui = new RecordMinigameUi();

        ui.Root = new GameObject("RecordMinigame", typeof(RectTransform));
        ui.Root.transform.SetParent(parent, false);
        RectTransform rootRt = ui.Root.GetComponent<RectTransform>();
        OfficeUiHelper.SetRect(rootRt, new Vector2(0f, -175f), new Vector2(780f, 130f));

        ui.Hint = OfficeUiHelper.CreateText(ui.Root.transform, "", 16, TextAlignmentOptions.Center, new Vector2(0f, 52f), new Vector2(760f, 36f), new Color(0.7f, 0.75f, 0.82f));

        GameObject trackGo = new GameObject("Track", typeof(RectTransform), typeof(Image));
        trackGo.transform.SetParent(ui.Root.transform, false);
        ui.Track = trackGo.GetComponent<Image>();
        ui.Track.color = new Color(0.08f, 0.09f, 0.12f, 1f);
        OfficeUiHelper.SetRect(ui.Track.rectTransform, new Vector2(0f, 8f), new Vector2(720f, 36f));

        ui.SweetZone = OfficeUiHelper.CreateImage("SweetZone", ui.Track.transform, new Color(0.2f, 0.75f, 0.38f, 0.7f));
        ui.SweetZone.gameObject.SetActive(false);

        ui.Cursor = OfficeUiHelper.CreateImage("Cursor", ui.Track.transform, new Color(1f, 0.9f, 0.25f, 1f));
        ui.Cursor.gameObject.SetActive(false);

        ui.RecordButton = OfficeUiHelper.CreateButton(ui.Root.transform, "ЗАПИСАТЬ", new Vector2(0f, -48f), new Vector2(220f, 44f), new Color(0.18f, 0.55f, 0.32f), out Image btnBg);
        btnBg.color = new Color(0.22f, 0.58f, 0.35f, 1f);

        ui.Status = OfficeUiHelper.CreateText(ui.Root.transform, "", 18, TextAlignmentOptions.Center, new Vector2(280f, -48f), new Vector2(400f, 36f), new Color(0.85f, 0.88f, 0.92f));

        return ui;
    }

    private static CallDefinition[] BuildCalls()
    {
        return new[]
        {
            new CallDefinition
            {
                Title = "Петров Илья Сергеевич",
                Dialogue = "Да-да, алло... Петров с «Прогресса»... Слушайте, нам там... значит... ...ленту конвейерную, ЛК-47, два рулона... Да, все... Ждем.",
                PauseBeforeRecord = 1f,
                RecordWindow = 3.5f,
                AutoRecord = false,
                ThoughtBefore = "Петров. Каждую среду. Как церковная служба, только про конвейерные ленты.",
                ThoughtSuccess = "Записано. Два рулона ленты для прогресса человечества.",
                ThoughtFail = "Ой, проспала. Может, его завод наконец остановится.",
                SmsSuccess = "Петров доволен. Редкость. Не расслабляйся. — М.",
                SmsFail = "Петров жалуется. Опять. Мой кабинет. 18:00. — М."
            },
            new CallDefinition
            {
                Title = "Сидорова Ирина Викторовна",
                Dialogue = "АЛЛО! К МЕНЕДЖЕРУ! У НАС АВАРИЯ, ВСЕ ТЕЧЕТ! НУЖЕН КЛАПАН ВК-7, СРОЧНО, СИЮ СЕКУНДУ! ...ВЫ МЕНЯ СЛЫШИТЕ ВООБЩЕ?!",
                PauseBeforeRecord = 0.5f,
                RecordWindow = 3f,
                AutoRecord = false,
                ThoughtBefore = "Сидорова. Всегда срочно, всегда авария.",
                ThoughtSuccess = "Клапан записан. Мир стал безопаснее. На 0.0001%.",
                ThoughtFail = "Пусть течет. Может, смоет все это оборудование к чертям.",
                SmsSuccess = "Сидорову успокоила. Неплохо. — М.",
                SmsFail = "Сидорова в ярости. Жди. — М."
            },
            new CallDefinition
            {
                Title = "Автомат №4",
                Dialogue = "ДОБРЫЙ ДЕНЬ. АВТОМАТИЗИРОВАННАЯ СИСТЕМА СКЛАДА №4. ЗАКАЗ №784. БОЛТЫ ГОСТ 7798-70, 3000 ШТУК. ПОДТВЕРДИТЕ.",
                PauseBeforeRecord = 0.4f,
                RecordWindow = 2.5f,
                AutoRecord = true,
                ThoughtBefore = "О, мой любимый. Без эмоций, без пауз.",
                ThoughtSuccess = "3000 болтов. Четко и ясно.",
                ThoughtFail = "3000 болтов. Четко и ясно.",
                SmsSuccess = "Склад подтверждён. — М.",
                SmsFail = "Склад подтверждён. — М."
            }
        };
    }

    private void DestroyUi()
    {
        if (uiRoot != null)
            Destroy(uiRoot);
        uiRoot = null;
    }

    private void OnDestroy() => DestroyUi();
}
