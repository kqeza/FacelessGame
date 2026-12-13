using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Ветка «Терапия»: мини-игра «хлопнуть подушку», чтобы очнуться.</summary>
public class HospitalPillowInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Очнуться";
    [SerializeField] private string nextQuest = "Прочитать карту";
    [SerializeField] private string prompt = "Подушка";
    [SerializeField] private int tapsRequired = 3;
    [SerializeField] private float tapWindow = 2.8f;

    [TextArea(2, 4)]
    [SerializeField] private string introThought = "Белый потолок. Гудит в ушах. Кто-то спрашивает, слышу ли я...";

    [TextArea(2, 4)]
    [SerializeField] private string successThought = "Открыла глаза. Больница. Палата 214. Значит, офис был не сном — или уже сном стал этот белый свет.";

    [TextArea(2, 3)]
    [SerializeField] private string failThought = "Не попала. Голос в темноте снова: «Анна?»";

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
        StartCoroutine(RunWakeMinigame());
    }

    private IEnumerator RunWakeMinigame()
    {
        running = true;
        OfficePlayerLock.Lock();
        UIManager.Instance?.ShowThought(introThought, 4f);
        yield return new WaitForSecondsRealtime(0.8f);

        uiRoot = OfficeUiHelper.CreateOverlayCanvas("HospitalPillowCanvas", 1280);
        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", uiRoot.transform, new Color(0f, 0f, 0f, 0.75f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(uiRoot.transform, "ПРОБУЖДЕНИЕ", out Image content);
        OfficeUiHelper.SetRect(panel, Vector2.zero, new Vector2(820f, 420f));

        HospitalMinigameUi.TimingBarUi bar = HospitalMinigameUi.CreateTimingBar(content.transform, "Хлопни по подушке в зелёной зоне", "ХЛОПНУТЬ", new Vector2(760f, 220f));
        bar.Hint.text = "Три удара в зелёной полосе — и ты проснёшься.";

        bool success = false;
        yield return HospitalMinigameUi.RunMultiTapInZone(bar, tapsRequired, tapWindow, 0.24f, r => success = r);

        Destroy(uiRoot);
        uiRoot = null;

        if (success)
        {
            completed = true;
            UIManager.Instance?.ShowThought(successThought, 6f);
            QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, 0.8f);
        }
        else
        {
            UIManager.Instance?.ShowThought(failThought, 4f);
        }

        OfficePlayerLock.Unlock();
        running = false;
    }

    private void OnDestroy()
    {
        if (uiRoot != null)
            Destroy(uiRoot);
    }
}
