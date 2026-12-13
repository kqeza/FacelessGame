using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>Меню паузы по Esc: звук, главное меню, выход.</summary>
public class PauseMenuController : MonoBehaviour
{
    public static PauseMenuController Instance { get; private set; }

    private GameObject canvasRoot;
    private GameObject mainPanel;
    private GameObject settingsPanel;
    private bool isOpen;
    private float timeScaleBeforePause = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= OnGlobalSceneLoaded;
        SceneManager.sceneLoaded += OnGlobalSceneLoaded;
        OnGlobalSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnGlobalSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (GameScenes.IsGameplay(scene.name))
            EnsureForGameplay();
        else
            DestroyInstance();
    }

    public static void EnsureForGameplay()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("PauseMenu");
            DontDestroyOnLoad(go);
            go.AddComponent<PauseMenuController>();
            return;
        }

        Instance.ResetForScene();
    }

    private static void DestroyInstance()
    {
        if (Instance == null)
            return;

        Object.Destroy(Instance.gameObject);
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildUi();
        HideAll();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (!GameFlow.IsGameplaySceneActive())
        {
            if (isOpen)
                Close();
            return;
        }

        if (!WasEscapePressed())
            return;

        if (isOpen)
            Close();
        else
            Open();
    }

    public static void CloseIfOpen()
    {
        if (Instance != null && Instance.isOpen)
            Instance.Close();
    }

    public void ResetForScene()
    {
        if (isOpen)
            Close();
        else if (Time.timeScale == 0f)
            Time.timeScale = 1f;

        if (canvasRoot == null)
            BuildUi();

        HideAll();
        GameMenuUi.EnsureEventSystem();
    }

    public void Open()
    {
        if (isOpen || !GameFlow.IsGameplaySceneActive())
            return;

        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;
        isOpen = true;

        if (canvasRoot == null)
            BuildUi();

        canvasRoot.SetActive(true);
        ShowMainPanel();
        GameMenuUi.EnsureEventSystem();
    }

    public void Close()
    {
        if (!isOpen)
            return;

        isOpen = false;
        Time.timeScale = timeScaleBeforePause > 0f ? timeScaleBeforePause : 1f;
        HideAll();
    }

    private static bool WasEscapePressed()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            return true;
#endif

        return false;
    }

    private void BuildUi()
    {
        GameMenuUi.EnsureEventSystem();
        canvasRoot = GameMenuUi.CreateMenuCanvas("PauseMenuCanvas");

        Image blocker = OfficeUiHelper.CreateImage("Blocker", canvasRoot.transform, new Color(0f, 0f, 0f, 0.55f));
        OfficeUiHelper.Stretch(blocker.rectTransform);
        blocker.raycastTarget = true;

        RectTransform panel = GameMenuUi.CreatePanel(canvasRoot.transform, "Пауза", new Vector2(480f, 520f));
        mainPanel = panel.gameObject;

        GameMenuUi.CreateMenuButton(panel, "Продолжить", new Vector2(0f, 120f), new Vector2(320f, 48f), Close);
        GameMenuUi.CreateMenuButton(panel, "Настройки", new Vector2(0f, 50f), new Vector2(320f, 48f), ShowSettingsPanel);
        GameMenuUi.CreateMenuButton(panel, "Главное меню", new Vector2(0f, -20f), new Vector2(320f, 48f),
            () => { Close(); GameFlow.ReturnToMainMenu(); });
        GameMenuUi.CreateMenuButton(panel, "Выход", new Vector2(0f, -90f), new Vector2(320f, 48f),
            () => { Close(); GameFlow.QuitGame(); });

        settingsPanel = BuildSettingsPanel(canvasRoot.transform);
    }

    private GameObject BuildSettingsPanel(Transform parent)
    {
        RectTransform panel = GameMenuUi.CreatePanel(parent, "Настройки", new Vector2(540f, 500f));
        panel.gameObject.SetActive(false);

        GameMenuUi.CreateVolumeSlider(panel, "Общая", GameSettings.MasterVolume, 85f,
            GameSettings.SetMasterVolume);
        GameMenuUi.CreateVolumeSlider(panel, "Музыка", GameSettings.MusicVolume, 15f,
            GameSettings.SetMusicVolume);
        GameMenuUi.CreateVolumeSlider(panel, "Звуки", GameSettings.SfxVolume, -55f,
            GameSettings.SetSfxVolume);

        GameMenuUi.CreateMenuButton(panel, "Назад", new Vector2(0f, -175f), new Vector2(280f, 44f), ShowMainPanel);
        return panel.gameObject;
    }

    private void ShowMainPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (mainPanel != null)
            mainPanel.SetActive(true);
    }

    private void ShowSettingsPanel()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    private void HideAll()
    {
        if (canvasRoot != null)
            canvasRoot.SetActive(false);
    }
}
