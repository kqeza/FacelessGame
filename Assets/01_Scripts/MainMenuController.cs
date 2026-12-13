using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Главное меню — фон, кнопки, настройки звука.</summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Опционально — свой фон")]
    [SerializeField] private Sprite backgroundOverride;

    private GameObject canvasRoot;
    private GameObject mainPanel;
    private GameObject settingsPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        GameSettings.Load();
        GameSettings.Apply();
        BuildUi();
        DisableUiNavigationHighlight();
    }

    private static void DisableUiNavigationHighlight()
    {
        EventSystem es = EventSystem.current;
        if (es == null)
            return;

        es.sendNavigationEvents = false;
        es.SetSelectedGameObject(null);
    }

    private void BuildUi()
    {
        GameMenuUi.EnsureEventSystem();
        canvasRoot = GameMenuUi.CreateMenuCanvas("MainMenuCanvas");

        BuildBackground(canvasRoot.transform);

        RectTransform content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(canvasRoot.transform, false);
        OfficeUiHelper.Stretch(content);

        RectTransform panel = GameMenuUi.CreateMenuPanel(content, "FACELESS", new Vector2(540f, 580f));
        mainPanel = panel.gameObject;

        TMP_Text subtitle = OfficeUiHelper.CreateText(panel, "Глава 1 — белый шум", 17, TextAlignmentOptions.Center,
            new Vector2(0f, 175f), new Vector2(440f, 36f), new Color(0.7f, 0.76f, 0.86f));
        subtitle.fontStyle = FontStyles.Italic;
        subtitle.raycastTarget = false;

        OfficeUiHelper.CreateText(panel, "Пробуждение в больнице", 14, TextAlignmentOptions.Center,
            new Vector2(0f, 145f), new Vector2(440f, 28f), new Color(0.55f, 0.6f, 0.68f)).raycastTarget = false;

        GameMenuUi.CreateMenuButton(panel, "Играть", new Vector2(0f, 55f), new Vector2(360f, 56f), OnPlayClicked);
        GameMenuUi.CreateMenuButton(panel, "Настройки", new Vector2(0f, -25f), new Vector2(360f, 52f), ShowSettings);
        GameMenuUi.CreateMenuButton(panel, "Выход", new Vector2(0f, -100f), new Vector2(360f, 52f), OnQuitClicked);

        settingsPanel = BuildSettings(content);
        settingsPanel.transform.SetAsLastSibling();
    }

    private void BuildBackground(Transform parent)
    {
        Sprite bgSprite = backgroundOverride != null ? backgroundOverride : MenuSprites.MenuBackground;

        if (bgSprite != null)
        {
            Image photo = GameMenuUi.CreateFullscreenImage(parent, bgSprite, new Color(0.55f, 0.58f, 0.62f, 1f));
            photo.type = Image.Type.Simple;
        }
        else
        {
            GameMenuUi.CreateTintOverlay(parent, new Color(0.12f, 0.14f, 0.18f, 1f));
        }

        GameMenuUi.CreateTintOverlay(parent, new Color(0.04f, 0.05f, 0.08f, 0.72f));
        GameMenuUi.CreateTintOverlay(parent, new Color(0.1f, 0.14f, 0.22f, 0.35f));

        Image bottomFade = GameMenuUi.CreateFullscreenImage(parent, null, new Color(0.02f, 0.03f, 0.05f, 0.85f));
        RectTransform rt = bottomFade.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = new Vector2(1f, 0.45f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private GameObject BuildSettings(Transform parent)
    {
        RectTransform panel = GameMenuUi.CreateMenuPanel(parent, "Настройки", new Vector2(540f, 500f));
        panel.gameObject.SetActive(false);

        GameMenuUi.CreateVolumeSlider(panel, "Общая", GameSettings.MasterVolume, 85f,
            GameSettings.SetMasterVolume);
        GameMenuUi.CreateVolumeSlider(panel, "Музыка", GameSettings.MusicVolume, 15f,
            GameSettings.SetMusicVolume);
        GameMenuUi.CreateVolumeSlider(panel, "Звуки", GameSettings.SfxVolume, -55f,
            GameSettings.SetSfxVolume);

        GameMenuUi.CreateMenuButton(panel, "Назад", new Vector2(0f, -175f), new Vector2(300f, 48f), ShowMain);
        return panel.gameObject;
    }

    private void OnPlayClicked()
    {
        Debug.Log("[MainMenu] Играть");
        GameFlow.StartNewGame();
    }

    private void OnQuitClicked()
    {
        Debug.Log("[MainMenu] Выход");
        GameFlow.QuitGame();
    }

    private void ShowSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    private void ShowMain()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
}
