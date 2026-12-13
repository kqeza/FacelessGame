using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HospitalChartFocusInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Осмотреть тумбочку";
    [SerializeField] private string nextQuest = "Посмотреть в окно";
    [SerializeField] private string prompt = "Тумбочка";

    [TextArea(2, 4)]
    [SerializeField] private string paperText = "ИВАНОВА Анна Сергеевна, 28 л. Сотрясение. Наблюдение.";

    [TextArea(2, 4)]
    [SerializeField] private string thought =
        "Иванова Анна Сергеевна. Двадцать восемь. Звучит как персонаж из документа про среднестатистического гражданина.";

    [SerializeField] private float holdDuration = 1.2f;

    private bool done;
    private bool running;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable() =>
        !done && !running && HospitalChapter1State.Path == HospitalPlayerPath.Investigation
        && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);

    public void Interact()
    {
        if (!IsInteractionAvailable()) return;
        StartCoroutine(FocusRoutine());
    }

    private IEnumerator FocusRoutine()
    {
        running = true;
        OfficePlayerLock.Lock();

        GameObject root = OfficeUiHelper.CreateOverlayCanvas("HospitalFocusCanvas", 1280);
        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", root.transform, new Color(0f, 0f, 0f, 0.8f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(root.transform, "БИРКА", out Image content);
        OfficeUiHelper.SetRect(panel, Vector2.zero, new Vector2(700f, 360f));

        Image paper = OfficeUiHelper.CreateImage("Paper", content.transform, new Color(0.92f, 0.93f, 0.88f, 1f));
        OfficeUiHelper.SetRect(paper.rectTransform, Vector2.zero, new Vector2(520f, 200f));

        TMP_Text label = OfficeUiHelper.CreateText(paper.transform, "???", 20, TextAlignmentOptions.Center, Vector2.zero, new Vector2(480f, 120f), new Color(0.2f, 0.22f, 0.28f));
        TMP_Text hint = OfficeUiHelper.CreateText(content.transform, "Удерживай кнопку / Пробел — сфокусироваться", 16, TextAlignmentOptions.Bottom, new Vector2(0f, -140f), new Vector2(600f, 32f), new Color(0.65f, 0.7f, 0.78f));

        float hold = 0f;
        while (hold < holdDuration)
        {
            if (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0))
                hold += Time.unscaledDeltaTime;
            else
                hold = Mathf.Max(0f, hold - Time.unscaledDeltaTime * 2f);

            label.text = hold >= holdDuration * 0.99f ? paperText : "???";
            yield return null;
        }

        Destroy(root);
        done = true;
        UIManager.Instance?.ShowThought(thought, 5f);
        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, 0.7f);

        OfficePlayerLock.Unlock();
        running = false;
    }
}
