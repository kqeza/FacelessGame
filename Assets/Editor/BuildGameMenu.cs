#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildGameMenu
{
    private const string DefaultBuildFolder = "Builds/Windows";

    [MenuItem("Faceless/Собрать игру (Windows EXE)")]
    public static void BuildWindowsExe()
    {
        if (!File.Exists("Assets/00_Scenes/00_MainMenu.unity"))
        {
            if (!EditorUtility.DisplayDialog("Faceless",
                    "Сцена 00_MainMenu не найдена. Создать сейчас?",
                    "Создать", "Отмена"))
                return;

            PrepareMainMenuSceneMenu.CreateMainMenuScene();
        }
        else
        {
            PrepareMainMenuSceneMenu.AddMainMenuToBuildSettings();
        }

        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string defaultPath = Path.Combine(projectRoot, DefaultBuildFolder);
        if (!Directory.Exists(defaultPath))
            Directory.CreateDirectory(defaultPath);

        string folder = EditorUtility.SaveFolderPanel("Папка для EXE", defaultPath, "");
        RestoreProjectWorkingDirectory(projectRoot);

        if (string.IsNullOrEmpty(folder))
            return;

        string exePath = Path.GetFullPath(Path.Combine(folder, "Faceless.exe"));

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0 || !scenes[0].EndsWith("00_MainMenu.unity"))
        {
            EditorUtility.DisplayDialog("Faceless",
                "В Build Settings первой должна быть сцена 00_MainMenu.\n" +
                "Меню: Faceless → Создать главное меню.",
                "OK");
            return;
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        RestoreProjectWorkingDirectory(projectRoot);

        BuildReport report = BuildPipeline.BuildPlayer(options);
        RestoreProjectWorkingDirectory(projectRoot);

        if (report.summary.result == BuildResult.Succeeded)
        {
            EditorUtility.RevealInFinder(exePath);
            EditorUtility.DisplayDialog("Faceless",
                "Сборка готова:\n" + exePath,
                "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Faceless",
                "Ошибка сборки. Смотри Console.",
                "OK");
        }
    }

    private static void RestoreProjectWorkingDirectory(string projectRoot)
    {
        if (!string.IsNullOrEmpty(projectRoot) && Directory.Exists(projectRoot))
            Directory.SetCurrentDirectory(projectRoot);
    }
}
#endif
