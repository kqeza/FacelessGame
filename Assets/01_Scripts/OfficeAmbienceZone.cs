using UnityEngine;

public class OfficeAmbienceZone : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string thought =
        "Гул разговоров, стук клавиатуры, принтер. Open-space, где все слышат, как ты дышишь.";

    private bool hasShown;

    public void Configure(string customThought)
    {
        if (!string.IsNullOrWhiteSpace(customThought))
            thought = customThought;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasShown || !other.CompareTag("Player"))
            return;

        hasShown = true;
        UIManager.Instance?.ShowThought(thought);
    }
}
