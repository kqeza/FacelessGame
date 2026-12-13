using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Общая UI-полоска тайминга (как запись в офисе).</summary>
public static class HospitalMinigameUi
{
    public struct TimingBarUi
    {
        public GameObject Root;
        public Image Track;
        public Image SweetZone;
        public Image Cursor;
        public TMP_Text Hint;
        public TMP_Text Status;
        public Button ActionButton;
    }

    public static TimingBarUi CreateTimingBar(Transform parent, string title, string buttonLabel, Vector2 panelSize)
    {
        TimingBarUi ui = new TimingBarUi();

        ui.Root = new GameObject("TimingMinigame", typeof(RectTransform));
        ui.Root.transform.SetParent(parent, false);
        OfficeUiHelper.SetRect(ui.Root.GetComponent<RectTransform>(), Vector2.zero, panelSize);

        OfficeUiHelper.CreateText(ui.Root.transform, title, 18, TextAlignmentOptions.Center, new Vector2(0f, panelSize.y * 0.38f), new Vector2(panelSize.x - 40f, 32f), new Color(0.85f, 0.88f, 0.92f));

        GameObject trackGo = new GameObject("Track", typeof(RectTransform), typeof(Image));
        trackGo.transform.SetParent(ui.Root.transform, false);
        ui.Track = trackGo.GetComponent<Image>();
        ui.Track.color = new Color(0.08f, 0.09f, 0.12f, 1f);
        OfficeUiHelper.SetRect(ui.Track.rectTransform, new Vector2(0f, 8f), new Vector2(panelSize.x - 80f, 36f));

        ui.SweetZone = OfficeUiHelper.CreateImage("SweetZone", ui.Track.transform, new Color(0.2f, 0.75f, 0.38f, 0.75f));
        ui.SweetZone.gameObject.SetActive(false);

        ui.Cursor = OfficeUiHelper.CreateImage("Cursor", ui.Track.transform, new Color(1f, 0.9f, 0.25f, 1f));
        ui.Cursor.gameObject.SetActive(false);

        ui.Hint = OfficeUiHelper.CreateText(ui.Root.transform, "", 15, TextAlignmentOptions.Center, new Vector2(0f, -panelSize.y * 0.22f), new Vector2(panelSize.x - 40f, 36f), new Color(0.65f, 0.7f, 0.78f));
        ui.Status = OfficeUiHelper.CreateText(ui.Root.transform, "", 17, TextAlignmentOptions.Center, new Vector2(0f, -panelSize.y * 0.38f), new Vector2(panelSize.x - 40f, 28f), new Color(0.9f, 0.85f, 0.5f));

        ui.ActionButton = OfficeUiHelper.CreateButton(ui.Root.transform, buttonLabel, new Vector2(0f, -panelSize.y * 0.48f), new Vector2(200f, 42f), new Color(0.22f, 0.55f, 0.35f), out _);

        return ui;
    }

    public static IEnumerator RunTapInZone(TimingBarUi ui, float windowDuration, float sweetZoneWidth, Action<bool> onResult)
    {
        float sweetStart = UnityEngine.Random.Range(0.3f, 0.72f - sweetZoneWidth);
        float sweetEnd = sweetStart + sweetZoneWidth;

        ui.SweetZone.gameObject.SetActive(true);
        StretchSweetZone(ui.SweetZone, sweetStart, sweetEnd);
        ui.Cursor.gameObject.SetActive(true);

        float elapsed = 0f;
        bool pressed = false;
        bool inZoneOnPress = false;

        void OnPress()
        {
            if (pressed)
                return;

            pressed = true;
            float t = Mathf.Clamp01(elapsed / windowDuration);
            inZoneOnPress = t >= sweetStart && t <= sweetEnd;
        }

        ui.ActionButton.onClick.AddListener(OnPress);

        while (elapsed < windowDuration && !pressed)
        {
            if (Input.GetKeyDown(KeyCode.Space))
                OnPress();

            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / windowDuration;
            SetCursorPosition(ui.Cursor, t);

            bool inZone = t >= sweetStart && t <= sweetEnd;
            ui.Cursor.color = inZone ? new Color(1f, 0.95f, 0.2f) : new Color(0.95f, 0.35f, 0.35f);
            ui.SweetZone.color = inZone ? new Color(0.35f, 1f, 0.5f, 0.95f) : new Color(0.2f, 0.75f, 0.38f, 0.75f);

            yield return null;
        }

        ui.ActionButton.onClick.RemoveAllListeners();
        onResult?.Invoke(inZoneOnPress);
    }

    public static IEnumerator RunMultiTapInZone(TimingBarUi ui, int requiredHits, float windowPerTap, float sweetZoneWidth, Action<bool> onResult)
    {
        int hits = 0;
        ui.Hint.text = $"Попади в зелёную зону ({requiredHits} раз). Пробел или кнопка.";

        while (hits < requiredHits)
        {
            ui.Status.text = $"Удар {hits + 1} / {requiredHits}";
            bool success = false;
            yield return RunTapInZone(ui, windowPerTap, sweetZoneWidth, r => success = r);

            if (!success)
            {
                onResult?.Invoke(false);
                yield break;
            }

            hits++;
            yield return new WaitForSecondsRealtime(0.25f);
        }

        onResult?.Invoke(true);
    }

    private static void StretchSweetZone(Image zone, float startNorm, float endNorm)
    {
        RectTransform rt = zone.rectTransform;
        rt.anchorMin = new Vector2(startNorm, 0f);
        rt.anchorMax = new Vector2(endNorm, 1f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void SetCursorPosition(Image cursor, float normalized)
    {
        RectTransform rt = cursor.rectTransform;
        RectTransform parent = rt.parent as RectTransform;
        if (parent == null) return;

        float w = parent.rect.width;
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(normalized * w, 0f);
        rt.sizeDelta = new Vector2(14f, -4f);
    }
}
