using UnityEngine;

public class HospitalDoorInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Подойти к двери";
    [SerializeField] private string nextQuest = "Поговорить с врачом";
    [SerializeField] private string prompt = "Дверь";

    [TextArea(2, 4)]
    [SerializeField] private string thought = "В коридор. Там, наверное, врач. И развилка, о которой я пока не знаю.";

    private bool completed;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable() => !completed && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);

    public void Interact()
    {
        if (completed) return;
        if (!IsInteractionAvailable()) return;

        completed = true;
        UIManager.Instance?.ShowThought(thought, 5f);
        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, 0.8f);
    }
}
