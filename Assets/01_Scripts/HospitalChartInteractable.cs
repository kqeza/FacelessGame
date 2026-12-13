using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HospitalChartInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Прочитать карту";
    [SerializeField] private string nextQuest = "Посмотреть в окно";
    [SerializeField] private string prompt = "Карта";

    [TextArea(3, 6)]
    [SerializeField] private string chartBody =
        "Пациентка: Анна К., 28 лет.\nПоступление: синкопа на рабочем месте.\nАнемия лёгкая. Наблюдение невролога.\nРекомендация: покой, анализы.";

    private static readonly string[] TermsInOrder = { "Синкопа", "28 лет", "Анемия" };

    [TextArea(2, 4)]
    [SerializeField] private string successThought = "Синкопа. Двадцать восемь. Анемия. Всё сходится. Слишком хорошо сходится.";

    private bool completed;
    private bool running;
    private GameObject uiRoot;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable() => !completed && !running && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);

    public void Interact()
    {
        if (completed || running) return;
        if (!IsInteractionAvailable()) return;
        StartCoroutine(RunChartMinigame());
    }

    private IEnumerator RunChartMinigame()
    {
        running = true;
        OfficePlayerLock.Lock();

        uiRoot = OfficeUiHelper.CreateOverlayCanvas("HospitalChartCanvas", 1280);
        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", uiRoot.transform, new Color(0f, 0f, 0f, 0.78f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(uiRoot.transform, "ИСТОРИЯ БОЛЕЗНИ", out Image content);
        OfficeUiHelper.SetRect(panel, Vector2.zero, new Vector2(860f, 520f));

        OfficeUiHelper.CreateText(content.transform, chartBody, 18, TextAlignmentOptions.TopLeft, new Vector2(0f, 80f), new Vector2(780f, 200f), new Color(0.88f, 0.9f, 0.94f));
        OfficeUiHelper.CreateText(content.transform, "Нажми выделенные слова по порядку:", 16, TextAlignmentOptions.Top, new Vector2(0f, -60f), new Vector2(760f, 28f), new Color(0.7f, 0.75f, 0.82f));

        int stepIndex = 0;
        List<Button> buttons = new List<Button>();
        List<string> shuffled = new List<string>(TermsInOrder);
        Shuffle(shuffled);

        float x = -220f;
        foreach (string term in shuffled)
        {
            string captured = term;
            Button btn = OfficeUiHelper.CreateButton(content.transform, term, new Vector2(x, -130f), new Vector2(200f, 44f), new Color(0.24f, 0.28f, 0.36f), out Image bg);
            buttons.Add(btn);
            x += 220f;

            btn.onClick.AddListener(() =>
            {
                if (captured != TermsInOrder[stepIndex])
                {
                    bg.color = new Color(0.75f, 0.22f, 0.22f);
                    UIManager.Instance?.ShowThought("Не то слово. Читай карту внимательнее.");
                    return;
                }

                bg.color = new Color(0.3f, 0.75f, 0.42f);
                btn.interactable = false;
                stepIndex++;
            });
        }

        while (stepIndex < TermsInOrder.Length)
            yield return null;

        yield return new WaitForSecondsRealtime(0.6f);

        completed = true;
        Destroy(uiRoot);
        uiRoot = null;

        UIManager.Instance?.ShowThought(successThought, 5f);
        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, 0.8f);

        OfficePlayerLock.Unlock();
        running = false;
    }

    private static void Shuffle(List<string> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private void OnDestroy()
    {
        if (uiRoot != null)
            Destroy(uiRoot);
    }
}
