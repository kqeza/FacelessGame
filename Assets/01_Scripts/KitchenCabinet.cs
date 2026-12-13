using UnityEngine;

public class KitchenCabinet : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [Header("Квест")]
    [SerializeField] private string requiredQuest = "Проверить кухонный шкаф";
    [SerializeField] private string nextQuest = "Приготовить чай";
    [SerializeField] private float nextQuestDelay = 1f;

    [Header("Текст")]
    [TextArea(3, 6)]
    public string thoughtText = "Чай «Бодрость». Ирония в том, что после него хочется только одного — обратно в кровать.";
    [TextArea(2, 4)]
    public string alreadyCheckedText = "Шкаф уже проверен. Чай, сахар и сомнительная бодрость найдены.";

    private bool checkedCabinet = false;

    public string GetPrompt() => checkedCabinet ? "Осмотреть шкаф" : "Проверить шкаф";
    public float GetInteractionRange() => 3.5f;

    public bool IsInteractionAvailable()
    {
        return !checkedCabinet && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(checkedCabinet ? alreadyCheckedText : "Сначала нужно выполнить текущий квест.");
            return;
        }

        if (checkedCabinet)
        {
            UIManager.Instance?.ShowThought(alreadyCheckedText);
            return;
        }

        checkedCabinet = true;
        UIManager.Instance?.ShowThought(thoughtText, 10f);
        QuestManager.Instance.CompleteAndShowQuest(requiredQuest, nextQuest, nextQuestDelay);
    }
}
