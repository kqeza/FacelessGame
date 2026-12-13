using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Переход между сценами под чёрным экраном. Runner живёт в DontDestroyOnLoad и доживает смену сцены.
/// </summary>
public static class SceneFadeTransition
{
    public static void BeginLoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
            return;

        ClearStaleFades();
        SceneFadeRunner.Ensure().BeginLoad(sceneName);
    }

    /// <summary>Убрать зависший чёрный экран (если корутина оборвалась при старой загрузке).</summary>
    public static void ClearStaleFades()
    {
        SceneFadeRunner[] runners = Object.FindObjectsByType<SceneFadeRunner>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SceneFadeRunner r in runners)
        {
            if (r != null)
                Object.Destroy(r.gameObject);
        }

        GameObject stale = GameObject.Find("SceneFadeBlack");
        if (stale != null)
            Object.Destroy(stale);
    }

    internal static GameObject CreateBlackScreen(int sortingOrder)
    {
        GameObject root = OfficeUiHelper.CreateOverlayCanvas("SceneFadeBlack", sortingOrder);
        Image black = OfficeUiHelper.CreateImage("Black", root.transform, Color.black);
        OfficeUiHelper.Stretch(black.rectTransform);
        black.color = Color.black;
        return root;
    }
}

internal class SceneFadeRunner : MonoBehaviour
{
    private const int SortOrder = 30000;
    private static SceneFadeRunner instance;

    public static SceneFadeRunner Ensure()
    {
        if (instance != null)
            return instance;

        GameObject go = new GameObject("SceneFadeRunner");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SceneFadeRunner>();
        return instance;
    }

    public void BeginLoad(string sceneName)
    {
        StopAllCoroutines();
        GameObject fadeRoot = SceneFadeTransition.CreateBlackScreen(SortOrder);
        fadeRoot.transform.SetParent(transform, false);
        StartCoroutine(LoadRoutine(sceneName, fadeRoot));
    }

    private IEnumerator LoadRoutine(string sceneName, GameObject fadeRoot)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        if (op == null)
        {
            SceneManager.LoadScene(sceneName);
            yield return null;
            Finish(fadeRoot);
            yield break;
        }

        op.allowSceneActivation = false;
        while (op.progress < 0.9f)
            yield return null;

        op.allowSceneActivation = true;
        while (!op.isDone)
            yield return null;

        yield return null;
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        Finish(fadeRoot);
    }

    private void Finish(GameObject fadeRoot)
    {
        if (fadeRoot != null)
            Destroy(fadeRoot);

        if (instance == this)
            instance = null;

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}
