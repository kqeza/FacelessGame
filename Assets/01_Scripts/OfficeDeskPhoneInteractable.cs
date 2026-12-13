using UnityEngine;

public class OfficeDeskPhoneInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Ответить на звонки";
    [SerializeField] private string prompt = "Телефон";

    [TextArea(2, 3)]
    [SerializeField] private string blockedThought = "Сначала нужно включить компьютер.";

    private bool callsFinished;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        if (callsFinished) return false;
        return QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (callsFinished) return;

        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(blockedThought);
            return;
        }

        OfficePhoneSystem phone = FindFirstObjectByType<OfficePhoneSystem>();
        if (phone == null)
        {
            Debug.LogError("[Office] OfficePhoneSystem не найден в сцене.");
            return;
        }

        phone.BeginCallSequence();
    }

    public void MarkCallsFinished() => callsFinished = true;
}
