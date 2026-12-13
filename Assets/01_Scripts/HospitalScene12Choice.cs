using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HospitalScene12Choice : MonoBehaviour
{
    [SerializeField] private float choiceTimer = 15f;

    [TextArea(2, 3)]
    [SerializeField] private string doctorQuestion = "Как самочувствие? Голова болит? Помните, что произошло?";

    private bool isActive;

    public void BeginChoice()
    {
        if (isActive || HospitalChapter1State.Scene12Done) return;
        StartCoroutine(ChoiceRoutine());
    }

    private static Vector3? GetPlayerPinPosition()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            return player.transform.position;

        HospitalLocationBootstrap bootstrap = Object.FindFirstObjectByType<HospitalLocationBootstrap>();
        if (bootstrap != null && bootstrap.GetSpawnPosition() is Vector3 spawn)
            return spawn;

        return null;
    }

    private IEnumerator ChoiceRoutine()
    {
        isActive = true;
        OfficePlayerLock.LockAt(GetPlayerPinPosition());

        GameObject root = OfficeUiHelper.CreateOverlayCanvas("HospitalScene12", 1650);
        Image dim = OfficeUiHelper.CreateImage("Dim", root.transform, new Color(0f, 0f, 0f, 0.82f));
        OfficeUiHelper.Stretch(dim.rectTransform);

        RectTransform panel = OfficeUiHelper.CreatePhonePanel(root.transform, "КРИТИЧЕСКИЙ ВЫБОР", out Image content);
        OfficeUiHelper.SetRect(panel, Vector2.zero, new Vector2(900f, 520f));

        OfficeUiHelper.CreateText(content.transform, "ВРАЧ:\n" + doctorQuestion, 19, TextAlignmentOptions.Top, new Vector2(0f, 160f), new Vector2(820f, 100f), new Color(0.85f, 0.78f, 0.65f));

        TMP_Text timerText = OfficeUiHelper.CreateText(content.transform, "", 22, TextAlignmentOptions.Top, new Vector2(0f, 60f), new Vector2(400f, 36f), new Color(1f, 0.75f, 0.4f));
        TMP_Text thoughtText = OfficeUiHelper.CreateText(content.transform, "", 17, TextAlignmentOptions.Top, new Vector2(0f, 10f), new Vector2(820f, 80f), new Color(0.7f, 0.74f, 0.82f));

        Button btnA = OfficeUiHelper.CreateButton(content.transform, "А — «Кто я? Не помню...»", new Vector2(0f, -90f), new Vector2(780f, 48f), new Color(0.28f, 0.32f, 0.42f), out _);
        Button btnB = OfficeUiHelper.CreateButton(content.transform, "Б — «Помню падение. Внутри пусто»", new Vector2(0f, -155f), new Vector2(780f, 48f), new Color(0.28f, 0.36f, 0.32f), out _);

        HospitalPlayerPath picked = HospitalPlayerPath.None;
        btnA.onClick.AddListener(() => picked = HospitalPlayerPath.Investigation);
        btnB.onClick.AddListener(() => picked = HospitalPlayerPath.Therapy);

        float timeLeft = choiceTimer;
        while (timeLeft > 0f && picked == HospitalPlayerPath.None)
        {
            timeLeft -= Time.unscaledDeltaTime;
            timerText.text = $"Спутанность сознания: {Mathf.CeilToInt(timeLeft)} сек";
            yield return null;
        }

        if (picked == HospitalPlayerPath.None)
            picked = HospitalPlayerPath.Therapy;

        thoughtText.text = picked == HospitalPlayerPath.Investigation
            ? "Работа... слово знакомое... Но пустое. Кто я? Хороший вопрос..."
            : "Падала. Пол твёрдый. А внутри — пустой холодильник, пустая голова. Консистентно.";

        yield return new WaitForSecondsRealtime(2.5f);
        Destroy(root);

        HospitalChapter1State.Scene12Done = true;
        HospitalChapter1State.Path = picked;
        OfficePlayerLock.Unlock();
        isActive = false;

        if (picked == HospitalPlayerPath.Investigation)
            FindFirstObjectByType<HospitalInvestigationPathSequence>()?.BeginChapter2A();
        else
            FindFirstObjectByType<HospitalTherapyPathSequence>()?.BeginFromScene12Choice();
    }
}
