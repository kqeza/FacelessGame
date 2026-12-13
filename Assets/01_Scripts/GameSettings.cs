using System;
using UnityEngine;

/// <summary>Громкость и базовые настройки (PlayerPrefs).</summary>
public static class GameSettings
{
    public static event Action VolumeChanged;
    private const string MasterVolumeKey = "Faceless_MasterVolume";
    private const string MusicVolumeKey = "Faceless_MusicVolume";
    private const string SfxVolumeKey = "Faceless_SfxVolume";

    public static float MasterVolume { get; private set; } = 0.85f;
    public static float MusicVolume { get; private set; } = 0.85f;
    public static float SfxVolume { get; private set; } = 0.85f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        Load();
        Apply();
    }

    public static void Load()
    {
        MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 0.85f);
        MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.85f);
        SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 0.85f);
    }

    public static void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
        Apply();
    }

    public static void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        Apply();
    }

    public static void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
        Apply();
    }

    public static void Apply()
    {
        AudioListener.volume = MasterVolume;
        VolumeChanged?.Invoke();
    }

    public static float GetEffectiveMusicVolume() => MasterVolume * MusicVolume;

    public static float GetEffectiveSfxVolume() => MasterVolume * SfxVolume;
}
