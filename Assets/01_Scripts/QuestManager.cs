using UnityEngine;
using TMPro;
using System.Collections;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("UI Квестов")]
    public GameObject questPanel;
    public TextMeshProUGUI questText;

    [Header("Настройки")]
    [SerializeField] private float completedQuestVisibleTime = 1.2f;

    public string currentQuest { get; private set; } = "";
    private bool isQuestActive = false;
    private bool isQuestCompleting = false;
    private Coroutine hideQuestCoroutine;
    private int questVersion = 0;

    public bool HasActiveQuest => isQuestActive && !string.IsNullOrEmpty(currentQuest);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[QUEST] В сцене найден второй QuestManager. Новая сцена перехватила Instance.");
        }

        Instance = this;
        if (questPanel != null) questPanel.SetActive(false);
    }

    private void Update()
    {
        if (isQuestActive && questPanel != null && !questPanel.activeSelf)
        {
            questPanel.SetActive(true);
            Debug.LogWarning("[QUEST] Панель была выключена извне! Восстанавливаю.");
        }
    }

    public void ShowQuest(string questName)
    {
        if (string.IsNullOrWhiteSpace(questName))
        {
            HideQuestImmediately();
            return;
        }

        if (currentQuest == questName && isQuestActive && !isQuestCompleting) return;

        CancelPendingHide();

        currentQuest = questName;
        isQuestActive = true;
        isQuestCompleting = false;
        questVersion++;

        if (questPanel != null && questText != null)
        {
            questText.text = questName;
            questPanel.SetActive(true);
        }

        Debug.Log($"[QUEST] ПОКАЗАН → {questName}");
    }

    public bool IsCurrentQuest(string questName)
    {
        return HasActiveQuest && currentQuest == questName;
    }

    public bool CompleteAndHideQuest(string expectedQuest = null)
    {
        if (!HasActiveQuest) return false;

        if (!string.IsNullOrEmpty(expectedQuest) && currentQuest != expectedQuest)
        {
            Debug.LogWarning($"[QUEST] Нельзя завершить «{expectedQuest}»: сейчас активен «{currentQuest}».");
            return false;
        }

        if (isQuestCompleting) return true;

        isQuestCompleting = true;
        int completedVersion = questVersion;
        string completedQuest = currentQuest;

        if (questText != null)
            questText.text = "<s>" + completedQuest + "</s>";

        if (questPanel != null)
            questPanel.SetActive(true);

        Debug.Log($"[QUEST] Завершён → {completedQuest}");

        CancelPendingHide();
        hideQuestCoroutine = StartCoroutine(HideQuestAfterDelay(completedVersion, completedQuestVisibleTime));
        return true;
    }

    public void CompleteAndShowQuest(string completedQuest, string nextQuest, float delay = 0.3f)
    {
        if (!CompleteAndHideQuest(completedQuest)) return;
        StartCoroutine(ShowQuestAfterDelay(nextQuest, delay));
    }

    private IEnumerator ShowQuestAfterDelay(string questName, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        ShowQuest(questName);
    }

    private IEnumerator HideQuestAfterDelay(int completedVersion, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (questVersion != completedVersion)
            yield break;

        hideQuestCoroutine = null;
        HideQuestImmediately();
    }

    private void HideQuestImmediately()
    {
        CancelPendingHide();

        if (questPanel != null)
            questPanel.SetActive(false);

        isQuestActive = false;
        isQuestCompleting = false;
        currentQuest = "";
        questVersion++;
        Debug.Log("[QUEST] Панель скрыта");
    }

    private void CancelPendingHide()
    {
        if (hideQuestCoroutine == null) return;

        StopCoroutine(hideQuestCoroutine);
        hideQuestCoroutine = null;
    }
}
