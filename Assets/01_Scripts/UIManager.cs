using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Мысли персонажа")]
    public GameObject thoughtPanel;
    public TextMeshProUGUI thoughtText;

    [Header("Подсказка [E]")]
    public GameObject interactionPanel;
    public TextMeshProUGUI interactionText;

    private TypewriterEffect typewriter;
    private Coroutine hideThoughtCoroutine;

    private void Awake()
    {
        Instance = this;

        if (thoughtPanel != null) thoughtPanel.SetActive(false);
        if (interactionPanel != null) interactionPanel.SetActive(false);

        if (thoughtText != null)
            typewriter = thoughtText.GetComponent<TypewriterEffect>();
    }

    // ====================== МЫСЛИ С ЭФФЕКТОМ ПЕЧАТИ ======================
    public void ShowThought(string text, float customDuration = -1f)
    {
        if (thoughtPanel == null || thoughtText == null || string.IsNullOrEmpty(text))
            return;

        thoughtPanel.SetActive(true);
        thoughtText.text = text;

        if (typewriter != null)
            typewriter.StartTyping(text);

        float duration = customDuration > 0 ? customDuration : CalculateThoughtDuration(text);

        if (hideThoughtCoroutine != null)
            StopCoroutine(hideThoughtCoroutine);

        hideThoughtCoroutine = StartCoroutine(HideThoughtAfter(duration));
    }

    private float CalculateThoughtDuration(string text)
    {
        int length = text.Length;

        if (length < 100) return 6.5f;
        if (length < 150) return 8f;
        if (length < 220) return 10f;
        if (length < 300) return 12f;
        return 14f;                    // для очень длинных мыслей
    }

    private IEnumerator HideThoughtAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (thoughtPanel != null)
            thoughtPanel.SetActive(false);
    }

    // ====================== ПОДСКАЗКА [E] ======================
    public void ShowInteractionPrompt(string prompt)
    {
        if (interactionPanel == null || interactionText == null) return;

        interactionText.text = prompt;
        interactionPanel.SetActive(true);
    }

    public void HideInteractionPrompt()
    {
        if (interactionPanel != null)
            interactionPanel.SetActive(false);
    }

    // Для экстренного скрытия
    public void HideAllThoughts()
    {
        if (thoughtPanel != null) thoughtPanel.SetActive(false);
    }
}
