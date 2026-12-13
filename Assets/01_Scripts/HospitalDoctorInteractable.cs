using UnityEngine;

public class HospitalDoctorInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Поговорить с врачом";
    [SerializeField] private string prompt = "Врач";

    [TextArea(2, 3)]
    [SerializeField] private string blockedThought = "Сначала нужно осмотреть палату.";

    private bool completed;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4.5f;

    public bool IsInteractionAvailable()
    {
        if (completed) return false;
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
        QuestManager.Instance?.CompleteAndHideQuest(requiredQuest);

        HospitalTherapyPathSequence sequence = FindFirstObjectByType<HospitalTherapyPathSequence>();
        if (sequence == null)
        {
            GameObject systems = GameObject.Find("Hospital_Systems");
            if (systems != null)
                sequence = systems.AddComponent<HospitalTherapyPathSequence>();
        }

        sequence?.PlayTherapyBranch();
    }
}
