public static class GameScenes
{
    public const string MainMenu = "00_MainMenu";
    public const string Apartment = "01_Office";
    public const string Office = "02_Office";
    public const string Hospital = "03_Hospital";

    public static string FirstLevel => Apartment;

    public static bool IsMainMenu(string sceneName) => sceneName == MainMenu;

    public static bool IsGameplay(string sceneName) =>
        sceneName == Apartment || sceneName == Office || sceneName == Hospital;
}
