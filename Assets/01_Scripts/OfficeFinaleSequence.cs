using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OfficeFinaleSequence : MonoBehaviour
{
    [TextArea(3, 6)]
    [SerializeField] private string finaleText =
        "СИНКОПА.\nДОСТАВЛЕНА В ПРИЕМНОЕ ОТДЕЛЕНИЕ\nГОРОДСКОЙ БОЛЬНИЦЫ №17.\nВРЕМЯ: 11:17.";

    [SerializeField] private string hospitalSceneName = "03_Hospital";
    [SerializeField] private float loadHospitalDelay = 0.5f;

    private bool hasPlayed;

    public void PlaySyncopeFinale()
    {
        if (hasPlayed) return;
        hasPlayed = true;
        StartCoroutine(FinaleRoutine());
    }

    private IEnumerator FinaleRoutine()
    {
        OfficePlayerLock.Lock();
        QuestManager.Instance?.CompleteAndHideQuest("Заполнить номенклатуру");

        GameObject root = OfficeUiHelper.CreateOverlayCanvas("OfficeFinaleCanvas", 1400);
        Image black = OfficeUiHelper.CreateImage("Black", root.transform, Color.black);
        OfficeUiHelper.Stretch(black.rectTransform);
        black.color = new Color(0f, 0f, 0f, 0f);

        float fadeIn = 0f;
        while (fadeIn < 1f)
        {
            fadeIn += Time.unscaledDeltaTime * 1.2f;
            black.color = new Color(0f, 0f, 0f, fadeIn);
            yield return null;
        }

        TMP_Text text = OfficeUiHelper.CreateText(root.transform, finaleText, 26, TextAlignmentOptions.Center, Vector2.zero, new Vector2(900f, 320f), new Color(0.88f, 0.86f, 0.82f));
        text.fontStyle = FontStyles.Bold;

        yield return new WaitForSecondsRealtime(5f);

        if (loadHospitalDelay > 0f)
            yield return new WaitForSecondsRealtime(loadHospitalDelay);

        Time.timeScale = 1f;
        OfficePlayerLock.Unlock();

        black.color = Color.black;

        if (!string.IsNullOrEmpty(hospitalSceneName))
        {
            SceneFadeTransition.BeginLoadScene(hospitalSceneName);
            Destroy(root);
            yield break;
        }

        Destroy(root);
    }
}
