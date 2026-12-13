using System.Collections;
using UnityEngine;

/// <summary>
/// Врач в сцене: расставь спрайт у кровати, выключи объект.
/// Катсцена 1.1 включает его, ведёт к двери и снова выключает.
/// </summary>
[DisallowMultipleComponent]
public class HospitalScene11DoctorActor : MonoBehaviour
{
    public const string DefaultObjectName = "Hospital_Doctor";

    [Tooltip("Куда идти. Пусто — объект Hospital_Door.")]
    [SerializeField] private Transform doorTarget;

    [SerializeField] private Vector3 doorOffset;
    [SerializeField] private float walkDuration = 2.8f;

    [Tooltip("Угол Z перед уходом к двери (0 = лицом в сторону ходьбы).")]
    [SerializeField] private float walkEulerZ;

    [SerializeField] private float turnDuration = 0.65f;

    private SpriteRenderer spriteRenderer;
    private Vector3 homePosition;
    private Quaternion homeRotation;
    private bool homeCaptured;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        CaptureHomePosition();

        if (doorTarget == null)
        {
            Transform door = FindSceneTransform("Hospital_Door");
            if (door != null)
                doorTarget = door;
        }

        if (Application.isPlaying)
            gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (!homeCaptured)
            CaptureHomePosition();
    }

    public void ShowForCutscene()
    {
        transform.position = homePosition;
        transform.rotation = homeRotation;
        gameObject.SetActive(true);

        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }
    }

    public void HideAfterCutscene()
    {
        gameObject.SetActive(false);
    }

    public IEnumerator WalkToDoorAndHide()
    {
        if (!gameObject.activeInHierarchy)
            yield break;

        yield return TurnToWalkRotation();

        Vector3 start = transform.position;
        Vector3 end = GetDoorPosition();

        float elapsed = 0f;
        while (elapsed < walkDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / walkDuration);
            t = t * t * (3f - 2f * t);
            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        transform.position = end;
        HideAfterCutscene();
    }

    public static HospitalScene11DoctorActor FindInScene()
    {
        HospitalScene11DoctorActor actor =
            Object.FindFirstObjectByType<HospitalScene11DoctorActor>(FindObjectsInactive.Include);
        if (actor != null)
            return actor;

        GameObject byName = FindSceneObject(DefaultObjectName);
        if (byName == null)
            return null;

        actor = byName.GetComponent<HospitalScene11DoctorActor>();
        if (actor == null)
            actor = byName.AddComponent<HospitalScene11DoctorActor>();

        return actor;
    }

    private Vector3 GetDoorPosition()
    {
        if (doorTarget != null)
            return doorTarget.position + doorOffset;

        Transform door = FindSceneTransform("Hospital_Door");
        if (door != null)
            return door.position + doorOffset;

        return homePosition + new Vector3(120f, -240f, 0f);
    }

    private IEnumerator TurnToWalkRotation()
    {
        Quaternion startRot = transform.rotation;
        Quaternion endRot = Quaternion.Euler(0f, 0f, walkEulerZ);

        float elapsed = 0f;
        while (elapsed < turnDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / turnDuration);
            t = t * t * (3f - 2f * t);
            transform.rotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        transform.rotation = endRot;
    }

    private void CaptureHomePosition()
    {
        homePosition = transform.position;
        homeRotation = transform.rotation;
        homeCaptured = true;
    }

    private static Transform FindSceneTransform(string objectName)
    {
        foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            Transform found = FindDeep(root.transform, objectName);
            if (found != null)
                return found;
        }

        return null;
    }

    private static GameObject FindSceneObject(string objectName)
    {
        Transform found = FindSceneTransform(objectName);
        return found != null ? found.gameObject : null;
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
}
