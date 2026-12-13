using UnityEngine;
using TMPro;
using System.Collections;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Typewriter Settings")]
    public float charsPerSecond = 25f;
    public bool startAutomatically = false;
    public string fullText = "";

    private TextMeshProUGUI textComponent;
    private Coroutine typingCoroutine;
    private bool isTyping = false;

    public bool IsTyping() => isTyping;

    void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        if (textComponent == null)
        {
            Debug.LogError("TypewriterEffect requires a TextMeshProUGUI component!");
            return;
        }

        // Store initial text
        if (string.IsNullOrEmpty(fullText))
        {
            fullText = textComponent.text;
        }
    }

    void OnEnable()
    {
        if (startAutomatically && !string.IsNullOrEmpty(fullText))
        {
            StartTyping();
        }
    }

    // Метод для запуска печатания с текстом по умолчанию (fullText)
    public void StartTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeTextRoutine());
    }

    // Метод для запуска печатания с переданным текстом
    public void StartTyping(string text)
    {
        fullText = text;
        StartTyping();
    }

    private IEnumerator TypeTextRoutine()
    {
        isTyping = true;
        textComponent.text = "";
        int totalChars = fullText.Length;

        for (int i = 0; i <= totalChars; i++)
        {
            textComponent.text = fullText.Substring(0, i);

            if (i > 0 && i < totalChars)
            {
                char currentChar = fullText[i];
                char prevChar = fullText[i - 1];

                if (prevChar == '.' || prevChar == '!' || prevChar == '?')
                {
                    yield return new WaitForSeconds(0.3f);
                }
                else if (prevChar == ',' || prevChar == ';' || prevChar == ':')
                {
                    yield return new WaitForSeconds(0.15f);
                }
            }

            yield return new WaitForSeconds(1f / charsPerSecond);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void SkipToEnd()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            textComponent.text = fullText;
            isTyping = false;
            typingCoroutine = null;
        }
    }

    public void Reset()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        textComponent.text = "";
        isTyping = false;
        typingCoroutine = null;
    }

    void OnDisable()
    {
        Reset();
    }
}