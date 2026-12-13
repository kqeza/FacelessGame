using UnityEngine;
using UnityEngine.Events;

public class QuestAreaTrigger : MonoBehaviour
{
    [Header("Квест")]
    [SerializeField] private string requiredQuest = "";
    [SerializeField] private string nextQuest = "";
    [SerializeField] private float nextQuestDelay = 0.5f;

    [Header("Триггер")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool triggerOnce = true;
    [SerializeField] private UnityEvent onTriggered;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && hasTriggered) return;
        if (!other.CompareTag(playerTag)) return;
        if (QuestManager.Instance == null) return;

        if (!string.IsNullOrEmpty(requiredQuest) && !QuestManager.Instance.IsCurrentQuest(requiredQuest))
            return;

        hasTriggered = true;
        onTriggered?.Invoke();

        if (string.IsNullOrEmpty(nextQuest))
        {
            QuestManager.Instance.CompleteAndHideQuest(requiredQuest);
        }
        else if (string.IsNullOrEmpty(requiredQuest))
        {
            QuestManager.Instance.ShowQuest(nextQuest);
        }
        else
        {
            QuestManager.Instance.CompleteAndShowQuest(requiredQuest, nextQuest, nextQuestDelay);
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}
