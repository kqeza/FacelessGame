using UnityEngine;

public class SceneLightingManager : MonoBehaviour
{
    public static SceneLightingManager Instance;

    [Header("Глобальное освещение")]
    public UnityEngine.Rendering.Universal.Light2D globalLight;

    public float darkIntensity = 0.18f;
    public float normalIntensity = 1f;

    private void Awake()
    {
        Instance = this;
    }

    public void SetDarkMode(bool isDark)
    {
        if (globalLight != null)
        {
            globalLight.intensity = isDark ? darkIntensity : normalIntensity;
        }
    }
}