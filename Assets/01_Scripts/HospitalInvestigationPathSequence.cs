using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>После выбора А — титр «БЕЛЫЙ ШУМ» и палата 214 (глава 2А).</summary>
public class HospitalInvestigationPathSequence : MonoBehaviour
{
    [SerializeField] private string chapterTitle = "ГЛАВА ПЕРВАЯ: БЕЛЫЙ ШУМ";
    [SerializeField] private string firstWardQuest = "Подняться";

    public void BeginChapter2A()
    {
        StartCoroutine(BeginRoutine());
    }

    private IEnumerator BeginRoutine()
    {
        GameObject player = GameObject.FindWithTag("Player");
        Vector3? pin = player != null ? player.transform.position : null;
        OfficePlayerLock.LockAt(pin);
        yield return ShowTitle(chapterTitle);
        OfficePlayerLock.Unlock();

        HospitalWardController ward = FindFirstObjectByType<HospitalWardController>();
        if (ward == null)
        {
            GameObject systems = GameObject.Find("Hospital_Systems");
            if (systems != null)
                ward = systems.AddComponent<HospitalWardController>();
        }

        ward?.EnableWard214Investigation(firstWardQuest);
    }

    private static IEnumerator ShowTitle(string title)
    {
        GameObject root = OfficeUiHelper.CreateOverlayCanvas("HospitalChapterTitle", 1700);
        Image black = OfficeUiHelper.CreateImage("Black", root.transform, Color.black);
        OfficeUiHelper.Stretch(black.rectTransform);

        float f = 0f;
        while (f < 1f)
        {
            f += Time.unscaledDeltaTime * 0.9f;
            black.color = new Color(0f, 0f, 0f, f);
            yield return null;
        }

        TMP_Text t = OfficeUiHelper.CreateText(root.transform, title, 28, TextAlignmentOptions.Center, Vector2.zero, new Vector2(900f, 80f), new Color(0.9f, 0.88f, 0.84f));
        t.fontStyle = FontStyles.Bold;

        yield return new WaitForSecondsRealtime(5f);
        Destroy(root);
    }
}
