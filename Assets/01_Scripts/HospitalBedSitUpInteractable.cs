using UnityEngine;

public class HospitalBedSitUpInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Подняться";
    [SerializeField] private string nextQuest = "Осмотреть тумбочку";
    [SerializeField] private string prompt = "Кровать";

    [TextArea(2, 4)]
    [SerializeField] private string thought =
        "Ого, я могу двигаться. Значит, не призрак. Хотя призракам, наверное, тоже кружится голова.";

    private bool done;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable() =>
        !done && HospitalChapter1State.Path == HospitalPlayerPath.Investigation
        && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);

    public void Interact()
    {
        if (!IsInteractionAvailable()) return;
        done = true;
        UIManager.Instance?.ShowThought(thought, 5f);
        QuestManager.Instance?.CompleteAndShowQuest(requiredQuest, nextQuest, 0.7f);
    }
}
