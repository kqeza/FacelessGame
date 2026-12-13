using UnityEngine;

public class BathroomTrigger : MonoBehaviour
{
    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;
        if (QuestManager.Instance == null || !QuestManager.Instance.IsCurrentQuest("Пойти в ванную комнату")) return;

        hasTriggered = true;

        Debug.Log("✅ BathroomTrigger сработал — выдаём квест Умыться");

        QuestManager.Instance.CompleteAndShowQuest(
            "Пойти в ванную комнату",
            "Умыться",
            0.6f
        );
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}
