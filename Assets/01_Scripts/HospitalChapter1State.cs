public enum HospitalPlayerPath
{
    None,
    Investigation,
    Therapy
}

public static class HospitalChapter1State
{
    public static bool Scene11Done;
    public static bool Scene12Done;
    public static HospitalPlayerPath Path = HospitalPlayerPath.None;

    public static void Reset()
    {
        Scene11Done = false;
        Scene12Done = false;
        Path = HospitalPlayerPath.None;
    }
}
