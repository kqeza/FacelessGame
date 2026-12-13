using UnityEngine;
using System.Collections;

public class Mirror : MonoBehaviour, IInteractable, IInteractionAvailability
{
    [TextArea(3, 6)]
    public string thoughtText = "О, смотри-ка — я. Тот самый человек, который вчера обещал себе «начать новую жизнь». Ну, технически это новая жизнь. Просто очень похожая на старую. Как близнецы-сиамцы, только со временем.";

    [Range(0.5f, 3f)] public float wipeSpeed = 1.2f;

    private Material mirrorMaterial;
    private bool isFullyWiped = false;
    private float currentBlur = 1f;

    private void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            mirrorMaterial = new Material(Shader.Find("Sprites/Default"));
            sr.material = mirrorMaterial;
            mirrorMaterial.SetFloat("_BlurAmount", 1f);
        }
    }

    public string GetPrompt() => isFullyWiped ? "Осмотреть зеркало" : "Протереть зеркало";
    public float GetInteractionRange() => 4f;

    public bool IsInteractionAvailable()
    {
        return !isFullyWiped && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest("Протереть зеркало");
    }

    public void Interact()
    {
        if (!IsInteractionAvailable())
        {
            if (isFullyWiped)
                UIManager.Instance?.ShowThought(thoughtText, 10f);
            else
                UIManager.Instance?.ShowThought("Сначала нужно выполнить текущий квест.");
            return;
        }

        // Защита от случайного взаимодействия
        if ((QuestManager.Instance == null || !QuestManager.Instance.IsCurrentQuest("Протереть зеркало")) && !isFullyWiped)
        {
            UIManager.Instance?.ShowThought("Сначала нужно выполнить текущий квест.");
            return;
        }

        if (isFullyWiped)
        {
            UIManager.Instance?.ShowThought(thoughtText, 10f);
            return;
        }

        UIManager.Instance?.ShowThought("Зеркало сильно запотело... Держи E и води мышкой, чтобы протереть.", 6f);
        StartCoroutine(WipeMirror());
    }

    private IEnumerator WipeMirror()
    {
        while (currentBlur > 0.05f)
        {
            currentBlur = Mathf.Lerp(currentBlur, 0f, wipeSpeed * Time.deltaTime * 4f);
            if (mirrorMaterial != null)
                mirrorMaterial.SetFloat("_BlurAmount", currentBlur);
            yield return null;
        }

        FinishWiping();
    }

    private void FinishWiping()
    {
        if (isFullyWiped) return;

        isFullyWiped = true;
        if (mirrorMaterial != null)
            mirrorMaterial.SetFloat("_BlurAmount", 0f);

        UIManager.Instance?.ShowThought(thoughtText, 10f);

        QuestManager.Instance?.CompleteAndShowQuest(
            "Протереть зеркало",
            "Пойти на кухню",
            1.2f
        );
    }
}
