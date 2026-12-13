using UnityEngine;

/// <summary>
/// Локация 3 = ГЛАВА 1 «Развилка — приёмный покой».
/// Старт: сцена 1.1 → 1.2 → ветка 2А (палата 214) или 2Б (титр + диспансер позже).
/// </summary>
public class HospitalLocationBootstrap : MonoBehaviour
{
    [Tooltip("Пустой объект на кровати — откуда стартует/замирает игрок. Если пусто, позиция из сцены не трогается.")]
    [SerializeField] private Transform playerSpawnPoint;

    [Tooltip("Старый центр палаты — только если нет playerSpawnPoint и включено.")]
    [SerializeField] private bool useLegacyCenterSpawn;
    [SerializeField] private Vector3 legacySpawnPosition = new Vector3(520f, 235f, 0f);

    [SerializeField] private bool skipChapter1IntroForDebug;

    private void Awake()
    {
        SceneFadeTransition.ClearStaleFades();
        OfficePlayerLock.ResetAll();
        PauseMenuController.EnsureForGameplay();

        if (!skipChapter1IntroForDebug)
            HospitalChapter1State.Reset();

        PlacePlayerAtSpawn();
        EnsureBlockingColliders();

        EnsureComponent<HospitalScene11Sequence>();
        EnsureComponent<HospitalScene12Choice>();
        EnsureComponent<HospitalInvestigationPathSequence>();
        EnsureComponent<HospitalTherapyPathSequence>();
        HospitalWardController ward = EnsureComponent<HospitalWardController>();
        ward?.EnsureWard214Visible();
    }

    private void Start()
    {
        if (skipChapter1IntroForDebug && HospitalChapter1State.Scene12Done)
        {
            if (HospitalChapter1State.Path == HospitalPlayerPath.Investigation)
                FindFirstObjectByType<HospitalWardController>()?.EnableWard214Investigation("Подняться");
            return;
        }

        FindFirstObjectByType<HospitalScene11Sequence>()?.Play();
    }

    private void PlacePlayerAtSpawn()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
            return;

        if (playerSpawnPoint != null)
            player.transform.position = playerSpawnPoint.position;
        else if (useLegacyCenterSpawn)
            player.transform.position = legacySpawnPosition;
        // иначе оставляем как расставлено в сцене (на кровати)
    }

    public Vector3? GetSpawnPosition()
    {
        if (playerSpawnPoint != null)
            return playerSpawnPoint.position;
        return null;
    }

    private T EnsureComponent<T>() where T : Component
    {
        T c = GetComponent<T>();
        if (c == null)
            c = gameObject.AddComponent<T>();
        return c;
    }

    private void EnsureBlockingColliders()
    {
        GameObject level = GameObject.Find("Hospital_Level");
        if (level == null)
            return;

        SolidSpriteCollider.EnsureForInteractables(level.transform.Find("Hospital_Interactables"));
    }
}
