using UnityEngine;

public class Fridge : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [TextArea(3, 6)]
    public string thoughtText = "Гастрономический выбор дня: огурцы в рассоле или кетчуп в томатном. Диетологи бы заплакали. Или посмеялись.";

    private bool opened = false;

    public string GetPrompt() => opened ? "Осмотреть холодильник" : "Открыть холодильник";
    public float GetInteractionRange() => 3.5f;

    public bool IsInteractionAvailable()
    {
        return !opened && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest("Открыть холодильник");
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(opened ? "Холодильник почти пустой..." : "Сначала нужно выполнить текущий квест.");
            return;
        }

        if (opened)
        {
            UIManager.Instance?.ShowThought("Холодильник почти пустой...");
            return;
        }

        opened = true;
        UIManager.Instance?.ShowThought(thoughtText, 10f);

        QuestManager.Instance.CompleteAndShowQuest(
            "Открыть холодильник",
            "Проверить кухонный шкаф",
            1.2f
        );
    }
}
