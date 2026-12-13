using UnityEngine;


public class OfficeLocationBootstrap : MonoBehaviour
{
    [Tooltip("Оставь выключенным. Офис строится в редакторе, не кодом.")]
    [SerializeField] private bool buildOfficeFromCode;

    private void Awake()
    {
        OfficePlayerLock.ResetAll();
        PauseMenuController.EnsureForGameplay();
        EnsureOfficeSystems();
        EnsureBlockingColliders();

        if (buildOfficeFromCode)
            Debug.LogWarning("[Office] buildOfficeFromCode включён — для ручной сборки выключи на OfficeLocationBootstrap.");

        EnsureOfficeQuest();
    }

    private void EnsureBlockingColliders()
    {
        GameObject level = GameObject.Find("Office_Level");
        if (level == null)
            return;

        Transform interactables = level.transform.Find("Office_Interactables");
        SolidSpriteCollider.EnsureForInteractables(interactables);
    }

    private void EnsureOfficeSystems()
    {
        if (GetComponent<OfficePhoneSystem>() == null) gameObject.AddComponent<OfficePhoneSystem>();
        if (GetComponent<OfficeNomenclatureMinigame>() == null) gameObject.AddComponent<OfficeNomenclatureMinigame>();
        if (GetComponent<OfficeFinaleSequence>() == null) gameObject.AddComponent<OfficeFinaleSequence>();
    }

    private void EnsureOfficeQuest()
    {
        if (QuestManager.Instance != null && !QuestManager.Instance.HasActiveQuest)
            QuestManager.Instance.ShowQuest("Включить компьютер");
    }
}
