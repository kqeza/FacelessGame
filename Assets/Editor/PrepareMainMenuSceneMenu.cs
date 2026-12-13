#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrepareMainMenuSceneMenu
{
    private const string ScenePath = "Assets/00_Scenes/00_MainMenu.unity";

    [MenuItem("Faceless/Создать главное меню (00_MainMenu)")]
    public static void CreateMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = new Color(0.06f, 0.07f, 0.1f, 1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.tag = "MainCamera";

        GameObject menu = new GameObject("MainMenu");
        menu.AddComponent<MainMenuController>();

        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        if (!AssetDatabase.IsValidFolder("Assets/00_Scenes"))
            AssetDatabase.CreateFolder("Assets", "00_Scenes");

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddMainMenuToBuildSettings();

        EditorUtility.DisplayDialog("Faceless",
            "Сцена главного меню создана:\n" + ScenePath +
            "\n\nОна добавлена в Build Settings первой (старт EXE).",
            "OK");
    }

    public static void AddMainMenuToBuildSettings()
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes.ToList()
            .Where(s => !s.path.EndsWith("00_MainMenu.unity"))
            .ToArray();

        var list = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        foreach (EditorBuildSettingsScene s in scenes)
            list.Add(s);

        EditorBuildSettings.scenes = list.ToArray();
    }
}
#endif
