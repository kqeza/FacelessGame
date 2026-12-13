using UnityEngine;

public class Sink : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [TextArea(3, 6)]
    public string thoughtText = "Холодно. Хорошо. Хоть что-то реальное. Вода холодная, лицо мокрое — это факты. В отличие от «стратегического видения компании на следующий квартал».";

    public ParticleSystem waterParticles;

    private bool hasWashed = false;

    public string GetPrompt() => hasWashed ? "Осмотреть раковину" : "Умыться";
    public float GetInteractionRange() => 3.5f;

    public bool IsInteractionAvailable()
    {
        return !hasWashed && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest("Умыться");
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            UIManager.Instance?.ShowThought(hasWashed ? "Раковина. Уже умылась." : "Сначала нужно подойти и выполнить текущий квест.");
            return;
        }

        if (hasWashed)
        {
            UIManager.Instance?.ShowThought("Раковина. Уже умылась.");
            return;
        }

        hasWashed = true;
        UIManager.Instance?.ShowThought(thoughtText, 10f);

        QuestManager.Instance.CompleteAndShowQuest(
            "Умыться",
            "Протереть зеркало",
            1f
        );
    }
}
