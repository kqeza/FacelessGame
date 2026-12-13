using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Начальные настройки")]
    public bool startFirstQuest = true;
    public string firstQuestName = "Выключить будильник";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (GameScenes.IsMainMenu(SceneManager.GetActiveScene().name))
            return;

        PauseMenuController.EnsureForGameplay();
        StartPrologue();
    }

    private void StartPrologue()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "02_Office")
        {
            if (QuestManager.Instance != null && !QuestManager.Instance.HasActiveQuest)
                QuestManager.Instance.ShowQuest("Включить компьютер");
            return;
        }

        if (sceneName == "03_Hospital")
        {
            // Квесты выдаёт HospitalLocationBootstrap после сцен 1.1–1.2
            return;
        }

        if (startFirstQuest && QuestManager.Instance != null && !QuestManager.Instance.HasActiveQuest)
            QuestManager.Instance.ShowQuest(firstQuestName);

        Debug.Log("GameManager: Пролог запущен. Первый квест показан.");
    }

    public void CompleteQuest(string questName = null)
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.CompleteAndHideQuest(questName);
        }
    }
}
