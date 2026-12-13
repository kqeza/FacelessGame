using UnityEngine;

public class KitchenTrigger : MonoBehaviour
{
    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;
        if (QuestManager.Instance == null || !QuestManager.Instance.IsCurrentQuest("Пойти на кухню")) return;

        hasTriggered = true;
        Debug.Log("✅ KitchenTrigger сработал");

        QuestManager.Instance.CompleteAndShowQuest(
            "Пойти на кухню",
            "Открыть холодильник",
            0.8f
        );
    }
}
