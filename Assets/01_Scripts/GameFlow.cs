using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameFlow
{
    public static void StartNewGame()
    {
        PrepareForSceneChange();
        SceneFadeTransition.BeginLoadScene(GameScenes.FirstLevel);
    }

    public static void ReturnToMainMenu()
    {
        PrepareForSceneChange();
        PauseMenuController.CloseIfOpen();
        SceneFadeTransition.BeginLoadScene(GameScenes.MainMenu);
    }

    public static void QuitGame()
    {
        PrepareForSceneChange();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void PrepareForSceneChange()
    {
        Time.timeScale = 1f;
        OfficePlayerLock.ForceUnlock();
        HospitalChapter1State.Reset();
        SceneFadeTransition.ClearStaleFades();

        if (GameManager.Instance != null)
            Object.Destroy(GameManager.Instance.gameObject);
    }

    public static bool IsGameplaySceneActive()
    {
        string name = SceneManager.GetActiveScene().name;
        return GameScenes.IsGameplay(name);
    }
}
