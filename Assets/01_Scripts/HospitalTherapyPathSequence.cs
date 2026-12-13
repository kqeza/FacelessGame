using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Вариант Б — путь «Терапия»: ответ героини, реакция врача, финал главы.
/// Сцена 1.2 вариант Б → титр «ДОБРОВОЛЬНЫЙ ПАЗЛ» → далее глава 2Б.
/// </summary>
public class HospitalTherapyPathSequence : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string thoughtDuringChoice =
        "Падала. Да. Пол — твёрдый. Потолок — высокий. А внутри... как всегда. Пустой холодильник, пустая голова, пустая жизнь. Консистентно, по крайней мере.";

    [TextArea(2, 5)]
    [SerializeField] private string playerAnswer =
        "Помню... что падала. Сознание теряла. Голова болит. Но внутри... пусто. Как и раньше. Всё равно пусто.";

    [TextArea(3, 6)]
    [SerializeField] private string doctorReaction =
        "Пустота... Да. Это не от удара. Удар — лишь следствие. Причина — в хроническом стрессе, выгорании, депрессивном эпизоде. " +
        "Наше отделение вам не поможет. Вам нужна помощь другого профиля. " +
        "Я оформлю направление в психоневрологический диспансер. Добровольно. " +
        "Это клиника, где вам помогут разобраться с этой пустотой.";

    [TextArea(2, 4)]
    [SerializeField] private string thoughtAfterDoctor =
        "Психоневрологический диспансер. Звучит как место, где собирают людей, которые устали притворяться нормальными. Честно, даже интересно.";

    [SerializeField] private string chapterTitle = "ГЛАВА ПЕРВАЯ: ДОБРОВОЛЬНЫЙ ПАЗЛ";

    [SerializeField] private string voiceNote = "[Озвучка: монотонно, ровно, без эмоций]";

    private bool isPlaying;

    /// <summary>Сцена 1.2 — вариант Б (сразу после приёмного покоя).</summary>
    public void BeginFromScene12Choice()
    {
        if (isPlaying) return;
        StartCoroutine(PlayRoutine(includeChapterTitle: true));
    }

    public void PlayTherapyBranch()
    {
        BeginFromScene12Choice();
    }

    private IEnumerator PlayRoutine(bool includeChapterTitle = true)
    {
        isPlaying = true;
        OfficePlayerLock.Lock();

        yield return ShowDialogueStep("АННА", playerAnswer, 8f, true);
        yield return ShowDialogueStep("ВРАЧ", doctorReaction, 11f, false);
        yield return ShowThoughtOnly(thoughtAfterDoctor, 6f);

        if (includeChapterTitle)
        {
            yield return ShowChapterEnd(chapterTitle);
            isPlaying = false;
            yield break;
        }

        OfficePlayerLock.Unlock();
        isPlaying = false;
    }

    private IEnumerator ShowDialogueStep(string speaker, string body, float duration, bool showVoiceNote)
    {
        GameObject root = CreateOverlay();
        Image black = OfficeUiHelper.CreateImage("Dim", root.transform, new Color(0f, 0f, 0f, 0.88f));
        OfficeUiHelper.Stretch(black.rectTransform);

        Color speakerColor = speaker switch
        {
            "АННА" => new Color(0.75f, 0.82f, 0.95f),
            "ВРАЧ" => new Color(0.85f, 0.78f, 0.65f),
            _ => new Color(0.7f, 0.75f, 0.82f)
        };

        OfficeUiHelper.CreateText(root.transform, speaker, 22, TextAlignmentOptions.Top, new Vector2(0f, 200f), new Vector2(860f, 36f), speakerColor);
        OfficeUiHelper.CreateText(root.transform, body, 20, TextAlignmentOptions.Top, new Vector2(0f, 40f), new Vector2(860f, 280f), new Color(0.92f, 0.93f, 0.96f));

        if (showVoiceNote)
            OfficeUiHelper.CreateText(root.transform, voiceNote, 14, TextAlignmentOptions.Bottom, new Vector2(0f, -200f), new Vector2(700f, 28f), new Color(0.55f, 0.58f, 0.62f));

        OfficeUiHelper.CreateText(root.transform, "[Клик / Пробел — дальше]", 14, TextAlignmentOptions.Bottom, new Vector2(0f, -240f), new Vector2(400f, 24f), new Color(0.45f, 0.48f, 0.52f));

        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                break;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        Destroy(root);
        yield return new WaitForSecondsRealtime(0.3f);
    }

    private IEnumerator ShowThoughtOnly(string thought, float duration)
    {
        UIManager.Instance?.ShowThought(thought, duration);
        yield return new WaitForSecondsRealtime(duration);
    }

    private IEnumerator ShowChapterEnd(string title)
    {
        GameObject root = CreateOverlay();
        Image black = OfficeUiHelper.CreateImage("Black", root.transform, Color.black);
        OfficeUiHelper.Stretch(black.rectTransform);
        black.color = new Color(0f, 0f, 0f, 0f);

        float fade = 0f;
        while (fade < 1f)
        {
            fade += Time.unscaledDeltaTime * 0.9f;
            black.color = new Color(0f, 0f, 0f, fade);
            yield return null;
        }

        TMP_Text titleLabel = OfficeUiHelper.CreateText(root.transform, title, 28, TextAlignmentOptions.Center, Vector2.zero, new Vector2(900f, 80f), new Color(0.9f, 0.88f, 0.84f));
        titleLabel.fontStyle = FontStyles.Bold;
        OfficeUiHelper.CreateText(root.transform, "(Глава 2Б — палата №7 — в следующем обновлении)", 16, TextAlignmentOptions.Center, new Vector2(0f, -60f), new Vector2(700f, 40f), new Color(0.5f, 0.52f, 0.55f));
        FinaleMenuUi.AddStandardButtons(root.transform, -140f, -210f);

        yield break;
    }

    private static GameObject CreateOverlay()
    {
        return OfficeUiHelper.CreateOverlayCanvas("HospitalTherapyBranchCanvas", 1500);
    }
}
