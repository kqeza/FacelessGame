using UnityEngine;



public class AlarmClock : MonoBehaviour, IInteractable, IInteractionAvailability

{

    [Header("Состояние")]

    public bool isAlarmOn = true;



    [Header("Спрайты")]

    public Sprite alarmOnSprite;

    public Sprite alarmOffSprite;



    [Header("Звук")]

    public AudioClip alarmSound;

    [Range(0f, 1f)] public float volume = 0.8f;



    [Header("Мысли")]

    [TextArea(2, 6)] public string thoughtWhenOn = "Ну вот. И снова оно. Это чувство, когда просыпаешься, а уже устал. Как будто во сне тоже работала.";



    private SpriteRenderer spriteRenderer;

    private AudioSource audioSource;

    private GameObject glowObject;



    private void Awake()

    {

        spriteRenderer = GetComponent<SpriteRenderer>();

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)

            audioSource = gameObject.AddComponent<AudioSource>();

    }



    private void OnEnable()

    {

        GameSettings.VolumeChanged += ApplyVolume;

    }



    private void OnDisable()

    {

        GameSettings.VolumeChanged -= ApplyVolume;

    }



    private void Start()

    {

        if (isAlarmOn)

            ActivateAlarm();

    }



    private void ActivateAlarm()

    {

        if (spriteRenderer != null && alarmOnSprite != null)

            spriteRenderer.sprite = alarmOnSprite;



        if (alarmSound != null && audioSource != null)

        {

            audioSource.clip = alarmSound;

            audioSource.loop = true;

            ApplyVolume();

            if (!audioSource.isPlaying)

                audioSource.Play();

        }



        CreateGlow();

        SceneLightingManager.Instance?.SetDarkMode(true);

    }



    private void ApplyVolume()

    {

        if (audioSource == null)

            return;



        audioSource.volume = volume * GameSettings.GetEffectiveSfxVolume();

    }



    private void CreateGlow()

    {

        if (glowObject != null) return;

        glowObject = new GameObject("Glow");

        glowObject.transform.SetParent(transform);

        glowObject.transform.localPosition = Vector3.zero;

        glowObject.transform.localScale = Vector3.one * 1.6f;



        var sr = glowObject.AddComponent<SpriteRenderer>();

        sr.sprite = alarmOnSprite;

        sr.sortingOrder = -1;

        var mat = new Material(Shader.Find("Sprites/Default"));

        sr.material = mat;

        mat.color = new Color(1f, 0.2f, 0.2f) * 3f;

    }



    public string GetPrompt() => isAlarmOn ? "Выключить будильник" : "Осмотреть";

    public float GetInteractionRange() => 4f;



    public bool IsInteractionAvailable()

    {

        return isAlarmOn && QuestManager.Instance != null && QuestManager.Instance.IsCurrentQuest("Выключить будильник");

    }



    public void Interact()

    {

        if (!IsInteractionAvailable()) return;



        if (isAlarmOn)

            TurnOffAlarm();

    }



    public void TurnOffAlarm()

    {

        if (!isAlarmOn) return;



        isAlarmOn = false;

        if (audioSource != null) audioSource.Stop();

        if (spriteRenderer != null && alarmOffSprite != null)

            spriteRenderer.sprite = alarmOffSprite;

        if (glowObject != null) glowObject.SetActive(false);



        SceneLightingManager.Instance?.SetDarkMode(false);

        UIManager.Instance?.ShowThought(thoughtWhenOn);



        QuestManager.Instance?.CompleteAndShowQuest(

            "Выключить будильник",

            "Пойти в ванную комнату",

            0.8f

        );

    }

}

