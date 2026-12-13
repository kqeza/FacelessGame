using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable
{
    [Header("Взаимодействие")]
    public string prompt = "Осмотреть";
    [TextArea(2, 5)]
    public string thoughtText = "";

    [Header("Настройки")]
    public float interactionRange = 4f;
    public bool showThought = true;

    public void Interact()
    {
        Debug.Log($"[INTERACT] {gameObject.name}");

        if (showThought && !string.IsNullOrEmpty(thoughtText))
        {
            UIManager.Instance?.ShowThought(thoughtText);
        }

        // Дополнительные действия можно делать через UnityEvent или наследование
    }

    public string GetPrompt() => prompt;
    public float GetInteractionRange() => interactionRange;
}