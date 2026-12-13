#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrepareOfficeSceneMenu
{
    private static readonly string[] KeepActiveRoots =
    {
        "Main Camera", "Player", "Global Light 2D", "Canvas_Main", "EventSystem",
        "GameManager", "SceneLightingManager", "OfficeLocationBootstrap",
        "Office_Level", "Office_Systems", "Office_Interactables"
    };

    [MenuItem("Faceless/Подготовить сцену офиса (02_Office) для ручной сборки")]
    public static void PrepareOfficeScene()
    {
        const string scenePath = "Assets/00_Scenes/02_Office.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            EditorUtility.DisplayDialog("Faceless", "Не найдена сцена:\n" + scenePath, "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        Scene scene = SceneManager.GetActiveScene();

        int hidden = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (ShouldKeep(root.name))
                continue;

            if (root.activeSelf)
            {
                root.SetActive(false);
                hidden++;
            }
        }

        GameObject levelRoot = GetOrCreateRoot("Office_Level");
        GetOrCreateRoot("Office_Systems");
        GameObject interactables = GetOrCreateRoot("Office_Interactables");
        interactables.transform.SetParent(levelRoot.transform, false);

        EnsureInteractablePlaceholder(interactables.transform, "OfficeComputer", typeof(OfficeComputerInteractable));
        EnsureInteractablePlaceholder(interactables.transform, "OfficePhone", typeof(OfficeDeskPhoneInteractable));
        EnsureInteractablePlaceholder(interactables.transform, "OfficeNomenclature", typeof(OfficeNomenclatureDeskInteractable));
        EnsureInteractablePlaceholder(interactables.transform, "OfficePrinter", typeof(OfficePrinterInteractable));

        OfficeLocationBootstrap bootstrap = Object.FindFirstObjectByType<OfficeLocationBootstrap>();
        if (bootstrap != null)
        {
            SerializedObject so = new SerializedObject(bootstrap);
            so.FindProperty("buildOfficeFromCode").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            player.transform.position = new Vector3(548f, 248f, player.transform.position.z);

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = levelRoot;

        EditorUtility.DisplayDialog(
            "Готово",
            $"Сцена {scenePath}\n\n" +
            $"• Спрятано объектов квартиры: {hidden}\n" +
            "• Созданы: Office_Level, Office_Interactables (заготовки с [E])\n" +
            "• Процедурная сборка выключена\n\n" +
            "Дальше: перетащи спрайты из Assets/02_Sprites/Office/ в Office_Level и расставь как в 01_Office.",
            "OK");
    }

    private static bool ShouldKeep(string name)
    {
        foreach (string keep in KeepActiveRoots)
        {
            if (name == keep)
                return true;
        }

        return false;
    }

    private static GameObject GetOrCreateRoot(string name)
    {
        GameObject existing = GameObject.Find(name);
        if (existing != null)
        {
            existing.SetActive(true);
            return existing;
        }

        return new GameObject(name);
    }

    private static void EnsureInteractablePlaceholder(Transform parent, string objectName, System.Type interactableType)
    {
        Transform child = parent.Find(objectName);
        GameObject go = child != null ? child.gameObject : new GameObject(objectName);
        go.transform.SetParent(parent, false);

        if (go.GetComponent(interactableType) == null)
            go.AddComponent(interactableType);

        BoxCollider2D col = go.GetComponent<BoxCollider2D>();
        if (col == null)
            col = go.AddComponent<BoxCollider2D>();

        col.isTrigger = true;
        col.size = new Vector2(1.5f, 1.5f);

        go.SetActive(true);
    }
}
#endif
