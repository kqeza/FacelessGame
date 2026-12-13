using UnityEngine;

public interface IInteractable
{
    string GetPrompt();           // Что писать в подсказке [E]
    void Interact();              // Что происходит при нажатии E
    float GetInteractionRange();  // Радиус (если нужно разный)
}

public interface IInteractionAvailability
{
    bool IsInteractionAvailable();
}
