using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HospitalFinaleSequence : MonoBehaviour
{
    [TextArea(3, 6)]
    [SerializeField] private string finaleText =
        "Палата №214 пройдена.\n\nЗа дверью — коридор, пост медсестры и доска объявлений.\n(Глава 2А.2 — в разработке.)";

    private bool hasPlayed;

    public void PlayEnd()
    {
        if (hasPlayed) return;
        hasPlayed = true;
        StartCoroutine(FinaleRoutine());
    }

    private IEnumerator FinaleRoutine()
    {
        OfficePlayerLock.Lock();

        GameObject root = OfficeUiHelper.CreateOverlayCanvas("HospitalFinaleCanvas", 1400);
        Image black = OfficeUiHelper.CreateImage("Black", root.transform, Color.black);
        OfficeUiHelper.Stretch(black.rectTransform);
        black.color = new Color(0f, 0f, 0f, 0f);

        float fadeIn = 0f;
        while (fadeIn < 1f)
        {
            fadeIn += Time.unscaledDeltaTime * 1f;
            black.color = new Color(0f, 0f, 0f, fadeIn);
            yield return null;
        }

        OfficeUiHelper.CreateText(root.transform, finaleText, 24, TextAlignmentOptions.Center, new Vector2(0f, 40f), new Vector2(880f, 300f), new Color(0.9f, 0.88f, 0.84f));
        OfficeUiHelper.CreateText(root.transform, "Конец локации 3 — Глава 1 продолжится позже", 18, TextAlignmentOptions.Center, new Vector2(0f, -120f), new Vector2(700f, 40f), new Color(0.55f, 0.55f, 0.58f));
        FinaleMenuUi.AddStandardButtons(root.transform, -200f, -270f);

        yield break;
    }
}
