#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrepareHospitalSceneMenu
{
    private static readonly string[] KeepActiveRoots =
    {
        "Main Camera", "Player", "Global Light 2D", "Canvas_Main", "EventSystem",
        "GameManager", "SceneLightingManager",
        "Hospital_Systems", "Hospital_Level", "Hospital_Interactables"
    };

    [MenuItem("Faceless/Подготовить сцену больницы (03_Hospital)")]
    public static void PrepareHospitalScene()
    {
        if (!PrepareCore(showDialog: true))
            return;
    }

    public static void PrepareHospitalSceneSilent()
    {
        PrepareCore(showDialog: false);
    }

    /// <summary>Для Unity batchmode: -executeMethod PrepareHospitalSceneMenu.PrepareHospitalSceneBatch</summary>
    public static void PrepareHospitalSceneBatch()
    {
        if (!PrepareCore(showDialog: false))
        {
            Debug.LogError("[PrepareHospitalScene] Batch prepare failed.");
            EditorApplication.Exit(1);
            return;
        }

        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[PrepareHospitalScene] Batch prepare OK.");
        EditorApplication.Exit(0);
    }

    private static bool PrepareCore(bool showDialog)
    {
        const string scenePath = "Assets/00_Scenes/03_Hospital.unity";
        if (!System.IO.File.Exists(scenePath))
        {
            if (showDialog)
                EditorUtility.DisplayDialog("Faceless", "Не найдена сцена:\n" + scenePath, "OK");
            return false;
        }

        if (showDialog && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return false;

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

        DisableOfficeBootstrap();

        GameObject systems = GetOrCreateRoot("Hospital_Systems");
        EnsureComponent<HospitalLocationBootstrap>(systems);
        HospitalScene11Sequence scene11 = EnsureComponent<HospitalScene11Sequence>(systems);
        WireDoctorInWard(scene11);
        EnsureComponent<HospitalFinaleSequence>(systems);
        EnsureComponent<HospitalWardController>(systems);

        GameObject levelRoot = GetOrCreateRoot("Hospital_Level");
        GameObject interactables = GetOrCreateRoot("Hospital_Interactables");
        interactables.transform.SetParent(levelRoot.transform, false);

        SetupScript<HospitalBedSitUpInteractable>(interactables.transform, "Hospital_Bed", new Vector3(470f, 248f, 0f));
        SetupScript<HospitalChartFocusInteractable>(interactables.transform, "Hospital_Chart", new Vector3(555f, 228f, 0f));
        SetupThought(interactables.transform, "Hospital_Window", "Посмотреть в окно", "Подойти к двери", "Окно",
            "Вид на стену. Прямо как из офиса. Стена молчит.", new Vector3(600f, 290f, 0f));
        SetupThought(interactables.transform, "Hospital_Door", "Подойти к двери", "", "Дверь",
            "Выход. В коридор. Скорее всего, в коридор — глава 2А.2 ещё впереди.", new Vector3(640f, 235f, 0f));

        SetupScript<HospitalPillowInteractable>(interactables.transform, "Hospital_Pillow_OLD", new Vector3(475f, 252f, 0f));
        GameObject pillowOld = interactables.transform.Find("Hospital_Pillow_OLD")?.gameObject;
        if (pillowOld != null)
            pillowOld.SetActive(false);

        HospitalLevelBuilder.Build(levelRoot);

        HospitalWardController ward = systems.GetComponent<HospitalWardController>();
        if (ward != null)
        {
            SerializedObject so = new SerializedObject(ward);
            so.FindProperty("ward214Root").objectReferenceValue = levelRoot;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        HospitalFinaleSequence finale = systems.GetComponent<HospitalFinaleSequence>();
        if (finale != null)
        {
            SerializedObject so = new SerializedObject(finale);
            so.FindProperty("finaleText").stringValue =
                "Палата №214 пройдена.\n\nЗа дверью — коридор, пост медсестры и доска объявлений.\n(Глава 2А.2 — в разработке.)";
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            player.transform.position = new Vector3(520f, 235f, player.transform.position.z);
            if (player.transform.localScale.x < 10f)
                player.transform.localScale = new Vector3(32.501072f, 29.158981f, 1f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = levelRoot;

        if (showDialog)
        {
            EditorUtility.DisplayDialog(
                "Локация 3 — больница",
                "Сцена 03_Hospital собрана.\n\n" +
                $"• Спрятано лишних объектов: {hidden}\n" +
                "• Hospital_Systems + палата 214 со спрайтами\n" +
                "• OfficeLocationBootstrap отключён\n\n" +
                "Play: 1.1 → 1.2 → А = квесты палаты.",
                "OK");
        }
        else
        {
            EditorSceneManager.SaveOpenScenes();
        }

        return true;
    }

    private static void DisableOfficeBootstrap()
    {
        foreach (OfficeLocationBootstrap bootstrap in Object.FindObjectsByType<OfficeLocationBootstrap>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            bootstrap.gameObject.SetActive(false);
            Debug.Log("[PrepareHospitalScene] OfficeLocationBootstrap отключён.");
        }
    }

    private static T EnsureComponent<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        if (c == null)
            c = go.AddComponent<T>();
        return c;
    }

    private static void WireDoctorInWard(HospitalScene11Sequence scene11)
    {
        if (scene11 == null)
            return;

        GameObject doctorGo = FindInSceneByName(HospitalScene11DoctorActor.DefaultObjectName);
        if (doctorGo == null)
            return;

        HospitalScene11DoctorActor actor = doctorGo.GetComponent<HospitalScene11DoctorActor>();
        if (actor == null)
            actor = doctorGo.AddComponent<HospitalScene11DoctorActor>();

        GameObject doorGo = FindInSceneByName("Hospital_Door");
        if (doorGo != null)
        {
            SerializedObject doctorSo = new SerializedObject(actor);
            doctorSo.FindProperty("doorTarget").objectReferenceValue = doorGo.transform;
            doctorSo.ApplyModifiedPropertiesWithoutUndo();
        }

        SerializedObject so = new SerializedObject(scene11);
        so.FindProperty("doctorInWard").objectReferenceValue = actor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject FindInSceneByName(string objectName)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform found = FindDeep(root.transform, objectName);
            if (found != null)
                return found.gameObject;
        }

        return null;
    }

    private static Transform FindDeep(Transform parent, string objectName)
    {
        if (parent.name == objectName)
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform found = FindDeep(parent.GetChild(i), objectName);
            if (found != null)
                return found;
        }

        return null;
    }

    private static void SetupScript<T>(Transform parent, string objectName, Vector3 pos) where T : Component
    {
        GameObject go = GetOrCreateChild(parent, objectName, pos);
        RemoveOthers(go, typeof(T));
        if (go.GetComponent<T>() == null)
            go.AddComponent<T>();
        EnsureTrigger(go);
        go.SetActive(true);
    }

    private static void SetupThought(Transform parent, string objectName, string req, string next, string prompt, string thought, Vector3 pos)
    {
        GameObject go = GetOrCreateChild(parent, objectName, pos);
        RemoveOthers(go, typeof(HospitalThoughtInteractable));
        HospitalThoughtInteractable comp = go.GetComponent<HospitalThoughtInteractable>();
        if (comp == null)
            comp = go.AddComponent<HospitalThoughtInteractable>();

        SerializedObject so = new SerializedObject(comp);
        so.FindProperty("requiredQuest").stringValue = req;
        so.FindProperty("nextQuest").stringValue = next;
        so.FindProperty("prompt").stringValue = prompt;
        so.FindProperty("thought").stringValue = thought;
        so.FindProperty("endChapter").boolValue = string.IsNullOrEmpty(next);
        so.ApplyModifiedPropertiesWithoutUndo();

        EnsureTrigger(go);
        go.SetActive(true);
    }

    private static void RemoveOthers(GameObject go, System.Type keep)
    {
        Component[] all = go.GetComponents<Component>();
        foreach (Component c in all)
        {
            if (c == null || c is Transform) continue;
            if (c.GetType() == keep) continue;
            if (c is HospitalBedSitUpInteractable or HospitalChartFocusInteractable or HospitalThoughtInteractable
                or HospitalPillowInteractable or HospitalChartInteractable or HospitalDoorInteractable
                or HospitalDoctorInteractable)
                Object.DestroyImmediate(c);
        }
    }

    private static GameObject GetOrCreateChild(Transform parent, string objectName, Vector3 pos)
    {
        Transform child = parent.Find(objectName);
        GameObject go = child != null ? child.gameObject : new GameObject(objectName);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        return go;
    }

    private static void EnsureTrigger(GameObject go)
    {
        BoxCollider2D col = go.GetComponent<BoxCollider2D>();
        if (col == null)
            col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.8f, 1.8f);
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
}
#endif
