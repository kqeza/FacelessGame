using UnityEngine;

/// <summary>Запуск мини-игры «Угасание» с рабочего стола (после звонков).</summary>
public class OfficeNomenclatureDeskInteractable : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [SerializeField] private string requiredQuest = "Заполнить номенклатуру";
    [SerializeField] private string prompt = "Номенклатура";

    [TextArea(2, 3)]
    [SerializeField] private string blockedThought = "Сначала нужно ответить на звонки.";

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        return QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest(requiredQuest);
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(blockedThought);
            return;
        }

        OfficeNomenclatureMinigame puzzle = FindFirstObjectByType<OfficeNomenclatureMinigame>();
        if (puzzle == null)
        {
            Debug.LogError("[Office] OfficeNomenclatureMinigame не найден.");
            return;
        }

        puzzle.TryOpen();
    }
}
