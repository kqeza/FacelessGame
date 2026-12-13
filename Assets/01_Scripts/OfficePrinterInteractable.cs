using UnityEngine;

public class OfficePrinterInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string prompt = "Принтер";
    [TextArea(2, 4)]
    [SerializeField] private string[] thoughts =
    {
        "Принтер жуёт бумагу и плюётся отчётами. Звук как у кашляющего динозавра.",
        "«Ошибка 0x000…» — мой любимый жанр литературы.",
        "Ещё один лист. Ещё одна таблица. Ещё один день."
    };

    private int thoughtIndex;

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => 3.5f;

    public void Interact()
    {
        if (thoughts == null || thoughts.Length == 0) return;
        UIManager.Instance?.ShowThought(thoughts[thoughtIndex % thoughts.Length]);
        thoughtIndex++;
    }
}
