using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OfficeComputerInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Включить компьютер";
    [SerializeField] private string nextQuest = "Ответить на звонки";
    [SerializeField] private string prompt = "Компьютер";
    [SerializeField] private float nextQuestDelay = 1f;

    [TextArea(3, 5)]
    [SerializeField] private string bootThought =
        "127 писем. Как 127 маленьких просьб умереть. И одно большое сообщение от Марины. Наверное, тоже просьба умереть, но срочно.";

    [TextArea(2, 3)]
    [SerializeField] private string blockedThought = "Сейчас не время для компьютера.";

    private bool hasBooted;
    private GameObject screenRoot;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        if (hasBooted) return false;
        return QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (hasBooted) return;

        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(blockedThought);
            return;
        }

        StartCoroutine(ShowComputerScreen());
    }

    private IEnumerator ShowComputerScreen()
    {
        OfficePlayerLock.Lock();
        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        screenRoot = OfficeUiHelper.CreateOverlayCanvas("OfficeComputerCanvas", 1200);

        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", screenRoot.transform, new Color(0f, 0f, 0f, 0.72f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        RectTransform monitor = OfficeUiHelper.CreatePhonePanel(screenRoot.transform, "РАБОЧИЙ КОМПЬЮТЕР", out Image screen);
        OfficeUiHelper.SetRect(monitor, Vector2.zero, new Vector2(940f, 580f));

        OfficeUiHelper.CreateText(screen.transform, "OUTLOOK — 127 непрочитанных", 20, TextAlignmentOptions.TopLeft, new Vector2(0f, 180f), new Vector2(780f, 36f), new Color(0.75f, 0.8f, 0.95f));
        OfficeUiHelper.CreateText(screen.transform, "EXCEL — Оборудование_В3_финал_окончательный_правки2", 18, TextAlignmentOptions.TopLeft, new Vector2(0f, 120f), new Vector2(780f, 36f), new Color(0.55f, 0.85f, 0.55f));
        OfficeUiHelper.CreateText(screen.transform, "МЕССЕНДЖЕР", 20, TextAlignmentOptions.TopLeft, new Vector2(0f, 50f), new Vector2(780f, 36f), new Color(0.95f, 0.75f, 0.45f));
        OfficeUiHelper.CreateText(screen.transform, "АННА, ТЫ ЗДЕСЬ?\n— Нач_Марина", 22, TextAlignmentOptions.TopLeft, new Vector2(0f, -20f), new Vector2(780f, 80f), new Color(1f, 0.55f, 0.45f));

        Button closeButton = OfficeUiHelper.CreateButton(monitor, "Закрыть", new Vector2(0f, -268f), new Vector2(220f, 44f), new Color(0.28f, 0.3f, 0.36f), out _);

        bool closed = false;
        closeButton.onClick.AddListener(() => closed = true);

        while (!closed)
            yield return null;

        Time.timeScale = previousTimeScale;
        Destroy(screenRoot);
        screenRoot = null;
        OfficePlayerLock.Unlock();

        hasBooted = true;
        UIManager.Instance?.ShowThought(bootThought);
        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, nextQuestDelay);
    }
}
