using UnityEngine;


public class HospitalThoughtInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest;
    [SerializeField] private string nextQuest;
    [SerializeField] private string prompt = "Осмотреть";
    [SerializeField] private float nextQuestDelay = 0.7f;
    [SerializeField] private bool endChapter;

    [TextArea(2, 5)]
    [SerializeField] private string thought;

    [TextArea(2, 3)]
    [SerializeField] private string blockedThought = "Сейчас не до этого.";

    private bool completed;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        if (completed) return false;
        if (HospitalChapter1State.Path != HospitalPlayerPath.Investigation)
            return false;
        return QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (completed) return;

        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(blockedThought);
            return;
        }

        completed = true;
        UIManager.Instance?.ShowThought(thought, 5.5f);

        if (endChapter)
        {
            QuestManager.Instance?.CompleteAndHideQuest(requiredQuest);
            FindFirstObjectByType<HospitalFinaleSequence>()?.PlayEnd();
            return;
        }

        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, nextQuestDelay);
    }
}
