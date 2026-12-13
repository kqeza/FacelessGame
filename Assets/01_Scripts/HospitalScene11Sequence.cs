using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Сцена 1.1 — Пробуждение в белом шуме (начало локации 3 / главы 1).</summary>
public class HospitalScene11Sequence : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string firstThought =
        "Белый... весь белый... Это что, офисная бумага? Я умерла и попала в ад из белых листов А4? Или это просто новый корпоративный стиль?";

    [TextArea(2, 5)]
    [SerializeField] private string doctorBlinkLine =
        "...девушка? Вы слышите меня? Моргните, если слышите.";

    [TextArea(3, 6)]
    [SerializeField] private string doctorExplainLine =
        "Хорошо. Вы в больнице. Вы потеряли сознание на работе, ударились головой. " +
        "У вас сотрясение и сильное переутомление. Я — доктор Андрей Викторович.";

    [TextArea(2, 4)]
    [SerializeField] private string afterDoctorThought =
        "Доктор. Выглядит уставшим. Знакомое чувство. Может, он тоже только что заполнял номенклатуру? " +
        "Нет, у него, наверное, своя номенклатура. «Пациенты и их диагнозы». Та же песня.";

    [Header("Врач в сцене")]
    [Tooltip("Объект со спрайтом врача у кровати (выключен в сцене). Имя по умолчанию: Hospital_Doctor.")]
    [SerializeField] private HospitalScene11DoctorActor doctorInWard;

    private bool isPlaying;

    private void Awake()
    {
        ResolveDoctorReference();
    }

    public void Play()
    {
        if (isPlaying || HospitalChapter1State.Scene11Done) return;
        ResolveDoctorReference();
        StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        isPlaying = true;
        OfficePlayerLock.LockAt(GetPlayerPinPosition());

        GameObject root = OfficeUiHelper.CreateOverlayCanvas("HospitalScene11", 1600);
        Image whiteWash = OfficeUiHelper.CreateImage("WhiteWash", root.transform, Color.white);
        OfficeUiHelper.Stretch(whiteWash.rectTransform);
        whiteWash.color = new Color(1f, 1f, 1f, 0.92f);

        Image blur = OfficeUiHelper.CreateImage("Blur", root.transform, new Color(0.95f, 0.96f, 0.98f, 0.55f));
        OfficeUiHelper.Stretch(blur.rectTransform);

        TMP_Text caption = OfficeUiHelper.CreateText(root.transform, "", 18, TextAlignmentOptions.Center, Vector2.zero, new Vector2(880f, 320f), new Color(0.15f, 0.17f, 0.22f));
        OfficeUiHelper.CreateText(root.transform, "[Приглушённые голоса, пикание монитора]", 14, TextAlignmentOptions.Bottom, new Vector2(0f, -220f), new Vector2(600f, 28f), new Color(0.45f, 0.48f, 0.55f));

        caption.text = firstThought;
        yield return WaitAdvance(7f);

        caption.color = new Color(0.2f, 0.22f, 0.28f);
        caption.text = "Над тобой — силуэт в белом халате...";

        if (doctorInWard != null)
            doctorInWard.ShowForCutscene();
        else
            Debug.LogWarning("[HospitalScene11] Нет врача в сцене. Создай объект Hospital_Doctor со спрайтом и компонентом HospitalScene11DoctorActor.");

        yield return WaitAdvance(3.5f);

        caption.text = "ВРАЧ (сквозь вату):\n" + doctorBlinkLine;
        OfficeUiHelper.CreateText(root.transform, "[Клик / Пробел — моргнуть]", 16, TextAlignmentOptions.Bottom, new Vector2(0f, -260f), new Vector2(400f, 28f), new Color(0.35f, 0.55f, 0.75f));
        yield return WaitAdvance(999f, requireClick: true);

        float focus = 0f;
        while (focus < 1f)
        {
            focus += Time.unscaledDeltaTime * 0.35f;
            whiteWash.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.92f, 0.55f, focus));
            blur.color = new Color(0.95f, 0.96f, 0.98f, Mathf.Lerp(0.55f, 0.1f, focus));
            yield return null;
        }

        caption.text = "ВРАЧ:\n" + doctorExplainLine;
        yield return WaitAdvance(8f);

        caption.text = afterDoctorThought;

        if (doctorInWard != null)
            yield return doctorInWard.WalkToDoorAndHide();

        yield return WaitAdvance(4f);

        Destroy(root);
        HospitalChapter1State.Scene11Done = true;
        OfficePlayerLock.Unlock();
        isPlaying = false;

        FindFirstObjectByType<HospitalScene12Choice>()?.BeginChoice();
    }

    private void ResolveDoctorReference()
    {
        if (doctorInWard != null)
            return;

        doctorInWard = HospitalScene11DoctorActor.FindInScene();
    }

    private static Vector3 GetPlayerPinPosition()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            return player.transform.position;

        HospitalLocationBootstrap bootstrap = Object.FindFirstObjectByType<HospitalLocationBootstrap>();
        if (bootstrap != null && bootstrap.GetSpawnPosition() is Vector3 spawn)
            return spawn;

        return Vector3.zero;
    }

    private static IEnumerator WaitAdvance(float maxTime, bool requireClick = false)
    {
        float t = 0f;
        while (t < maxTime)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                yield break;
            if (!requireClick)
                t += Time.unscaledDeltaTime;
            yield return null;
        }
    }
}
