using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OfficeNomenclatureMinigame : MonoBehaviour
{
    private struct PairRow
    {
        public string Client;
        public string Equipment;
        public string Thought;
    }

    [SerializeField] private string requiredQuest = "Заполнить номенклатуру";

    private bool isRunning;
    private GameObject uiRoot;
    private Image fatigueOverlay;
    private readonly List<PairRow> manualRows = new();
    private readonly List<Button> clientButtons = new();
    private readonly List<Button> equipmentButtons = new();
    private readonly List<string> equipmentLabels = new();
    private readonly HashSet<int> solvedClientIndices = new();

    private int selectedClientIndex = -1;
    private int matchedCount;

    public void TryOpen()
    {
        if (isRunning) return;
        if (QuestManager.Instance == null || !QuestManager.Instance.IsCurrentQuest(requiredQuest))
            return;

        StartCoroutine(RunPuzzle());
    }

    private IEnumerator RunPuzzle()
    {
        isRunning = true;
        OfficePlayerLock.Lock();

        manualRows.Clear();
        manualRows.AddRange(GetManualRows());

        BuildPuzzleUi();
        UIManager.Instance?.ShowThought("Слева — клиент. Справа — его оборудование. Сопоставь 4 пары.", 7f);

        yield return new WaitUntil(() => uiRoot == null);

        OfficePlayerLock.Unlock();
        isRunning = false;
    }

    private void BuildPuzzleUi()
    {
        DestroyUi();
        clientButtons.Clear();
        equipmentButtons.Clear();
        equipmentLabels.Clear();
        solvedClientIndices.Clear();
        selectedClientIndex = -1;
        matchedCount = 0;

        if (manualRows.Count == 0)
            manualRows.AddRange(GetManualRows());

        uiRoot = OfficeUiHelper.CreateOverlayCanvas("NomenclatureCanvas", 1300);

        Image backdrop = OfficeUiHelper.CreateImage("Backdrop", uiRoot.transform, new Color(0f, 0f, 0f, 0.78f));
        OfficeUiHelper.Stretch(backdrop.rectTransform);

        GameObject fatigueGo = new GameObject("Fatigue", typeof(RectTransform), typeof(Image));
        fatigueGo.transform.SetParent(uiRoot.transform, false);
        fatigueOverlay = fatigueGo.GetComponent<Image>();
        fatigueOverlay.color = new Color(0f, 0f, 0f, 0f);
        fatigueOverlay.raycastTarget = false;
        OfficeUiHelper.Stretch(fatigueOverlay.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(uiRoot.transform, "НОМЕНКЛАТУРА", out Image content);
        OfficeUiHelper.SetRect(panel, Vector2.zero, new Vector2(1020f, 580f));
        content.raycastTarget = false;

        Transform rows = content.transform;

        OfficeUiHelper.CreateText(rows, "Сопоставь клиента слева с оборудованием справа", 16, TextAlignmentOptions.Top,
            new Vector2(0f, 155f), new Vector2(900f, 28f), new Color(0.65f, 0.7f, 0.78f));

        OfficeUiHelper.CreateText(rows, "КЛИЕНТ", 15, TextAlignmentOptions.Top, new Vector2(-255f, 118f), new Vector2(200f, 24f),
            new Color(0.55f, 0.75f, 0.95f));
        OfficeUiHelper.CreateText(rows, "ОБОРУДОВАНИЕ", 15, TextAlignmentOptions.Top, new Vector2(255f, 118f), new Vector2(220f, 24f),
            new Color(0.55f, 0.95f, 0.7f));

        Image divider = OfficeUiHelper.CreateImage("Divider", rows, new Color(0.35f, 0.38f, 0.45f, 0.6f));
        OfficeUiHelper.SetRect(divider.rectTransform, Vector2.zero, new Vector2(3f, 300f));

        List<string> shuffledEquipment = new List<string>();
        foreach (PairRow row in manualRows)
            shuffledEquipment.Add(row.Equipment);
        Shuffle(shuffledEquipment);

        float[] rowY = { 72f, 12f, -48f, -108f };

        for (int i = 0; i < manualRows.Count; i++)
        {
            int clientIndex = i;
            PairRow row = manualRows[i];
            float y = rowY[i];

            Button clientBtn = OfficeUiHelper.CreateButton(
                rows, row.Client, new Vector2(-255f, y), new Vector2(380f, 46f),
                new Color(0.24f, 0.28f, 0.36f), out _);
            clientBtn.onClick.AddListener(() => OnClientClicked(clientIndex));
            clientButtons.Add(clientBtn);
        }

        for (int i = 0; i < shuffledEquipment.Count; i++)
        {
            int equipmentIndex = i;
            string label = shuffledEquipment[i];
            equipmentLabels.Add(label);
            float y = rowY[i];

            Button eqBtn = OfficeUiHelper.CreateButton(
                rows, label, new Vector2(255f, y), new Vector2(380f, 46f),
                new Color(0.24f, 0.3f, 0.28f), out _);
            eqBtn.onClick.AddListener(() => OnEquipmentClicked(equipmentIndex));
            equipmentButtons.Add(eqBtn);
        }
    }

    private void OnClientClicked(int clientIndex)
    {
        if (solvedClientIndices.Contains(clientIndex))
            return;

        selectedClientIndex = clientIndex;
        for (int i = 0; i < clientButtons.Count; i++)
        {
            Image img = clientButtons[i].GetComponent<Image>();
            if (img == null) continue;

            bool selected = i == clientIndex && !solvedClientIndices.Contains(i);
            img.color = selected ? new Color(0.45f, 0.65f, 0.85f) : new Color(0.22f, 0.26f, 0.34f);
        }

        UIManager.Instance?.ShowThought($"Выбран: {manualRows[clientIndex].Client}", 2.5f);
    }

    private void OnEquipmentClicked(int equipmentIndex)
    {
        if (selectedClientIndex < 0)
        {
            UIManager.Instance?.ShowThought("Сначала нажми клиента слева.");
            return;
        }

        if (equipmentIndex < 0 || equipmentIndex >= equipmentLabels.Count)
            return;

        string picked = equipmentLabels[equipmentIndex];
        string expected = manualRows[selectedClientIndex].Equipment;

        if (picked != expected)
        {
            UIManager.Instance?.ShowThought($"Неверно. Для «{manualRows[selectedClientIndex].Client}» нужно другое оборудование.", 4f);
            StartCoroutine(FlashButtonRed(equipmentButtons[equipmentIndex]));
            return;
        }

        int clientIndex = selectedClientIndex;
        solvedClientIndices.Add(clientIndex);
        matchedCount++;

        LockPair(clientIndex, equipmentIndex);
        ApplyFatigue(matchedCount);
        UIManager.Instance?.ShowThought(manualRows[clientIndex].Thought, 6f);

        selectedClientIndex = -1;
        ResetClientHighlights();

        if (matchedCount >= 4)
            StartCoroutine(FinishWithCollapse());
    }

    private void LockPair(int clientIndex, int equipmentIndex)
    {
        Color done = new Color(0.35f, 0.78f, 0.45f);

        if (clientIndex < clientButtons.Count)
        {
            Button c = clientButtons[clientIndex];
            c.interactable = false;
            Image ci = c.GetComponent<Image>();
            if (ci != null) ci.color = done;
        }

        if (equipmentIndex < equipmentButtons.Count)
        {
            Button e = equipmentButtons[equipmentIndex];
            e.interactable = false;
            Image ei = e.GetComponent<Image>();
            if (ei != null) ei.color = done;
        }
    }

    private void ResetClientHighlights()
    {
        for (int i = 0; i < clientButtons.Count; i++)
        {
            if (solvedClientIndices.Contains(i)) continue;
            Image img = clientButtons[i].GetComponent<Image>();
            if (img != null) img.color = new Color(0.22f, 0.26f, 0.34f);
        }
    }

    private IEnumerator FlashButtonRed(Button button)
    {
        Image img = button.GetComponent<Image>();
        if (img == null) yield break;

        Color baseColor = img.color;
        RectTransform rect = button.GetComponent<RectTransform>();
        Vector2 pos = rect.anchoredPosition;

        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.unscaledDeltaTime;
            img.color = Color.Lerp(new Color(0.9f, 0.25f, 0.25f), baseColor, t / 0.35f);
            rect.anchoredPosition = pos + new Vector2(Mathf.Sin(t * 50f) * 5f, 0f);
            yield return null;
        }

        img.color = baseColor;
        rect.anchoredPosition = pos;
    }

    private IEnumerator FinishWithCollapse()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        UIManager.Instance?.ShowThought("Пять... даже... не могу... держать...", 4f);
        yield return new WaitForSecondsRealtime(1f);

        Image white = OfficeUiHelper.CreateImage("Whiteout", uiRoot.transform, Color.white);
        OfficeUiHelper.Stretch(white.rectTransform);

        float fade = 0f;
        while (fade < 1f)
        {
            fade += Time.unscaledDeltaTime * 0.85f;
            white.color = new Color(1f, 1f, 1f, fade);
            yield return null;
        }

        DestroyUi();
        FindFirstObjectByType<OfficeFinaleSequence>()?.PlaySyncopeFinale();
    }

    private void ApplyFatigue(int count)
    {
        if (fatigueOverlay == null) return;
        float alpha = count switch
        {
            1 => 0.2f,
            2 => 0.35f,
            3 => 0.52f,
            _ => 0.68f
        };
        fatigueOverlay.color = new Color(0f, 0f, 0f, alpha);
    }

    private static List<PairRow> GetManualRows()
    {
        return new List<PairRow>
        {
            new PairRow { Client = "Петров И.С.", Equipment = "Лента ЛК-47", Thought = "Один. Петров и его лента." },
            new PairRow { Client = "Сидорова И.В.", Equipment = "Клапан ВК-7", Thought = "Два. Сидорова и клапан. Драма с утечкой." },
            new PairRow { Client = "Завод Восток", Equipment = "Шестерня ЗУБ-12", Thought = "Три. Шестерня для «Востока»." },
            new PairRow { Client = "ООО СтальПро", Equipment = "Подшипник ПШ-5", Thought = "Четыре. Подшипник. Круглый, как мои дни." }
        };
    }

    private static void Shuffle(List<string> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private void DestroyUi()
    {
        if (uiRoot != null)
            Destroy(uiRoot);
        uiRoot = null;
        clientButtons.Clear();
        equipmentButtons.Clear();
        equipmentLabels.Clear();
        solvedClientIndices.Clear();
        selectedClientIndex = -1;
        matchedCount = 0;
    }
}
