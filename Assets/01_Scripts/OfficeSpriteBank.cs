using UnityEngine;

[CreateAssetMenu(fileName = "OfficeSpriteBank", menuName = "Faceless/Office Sprite Bank")]
public class OfficeSpriteBank : ScriptableObject
{
    [Header("Звонки / SMS")]
    public Sprite phoneDialogPanel;
    public Sprite phoneHandset;
    public Sprite phoneEarIcon;
    public Sprite phoneRecordButton;
    public Sprite phoneRecordGlow;

    [Header("Катсцена — окно")]
    public Sprite heroineFace;
    public Sprite windowFrame;
    public Sprite windowGlass;
    public Sprite busSprite;
    public Sprite buildingSprite;

    private static OfficeSpriteBank _instance;

    public static OfficeSpriteBank Instance
    {
        get
        {
            if (_instance == null)
                _instance = Resources.Load<OfficeSpriteBank>("OfficeSpriteBank");
            return _instance;
        }
    }

    public const string DialogPanel5Name = "DialogPanel_5";

    public static Sprite GetDialogPanel() => OfficeSprites.DialogPanel5;

    public static Sprite GetByName(string spriteName)
    {
        if (string.IsNullOrEmpty(spriteName))
            return null;

        OfficeSpriteBank bank = Instance;
        if (bank == null)
            return LoadFromResources(spriteName);

        switch (spriteName)
        {
            case "DialogPanel":
            case "DialogPanel_0":
            case DialogPanel5Name:
                return bank.phoneDialogPanel != null ? bank.phoneDialogPanel : LoadFromResources(spriteName);
            case "Phone":
                return bank.phoneHandset;
            case "PersFace":
                return bank.heroineFace;
            default:
                return LoadFromResources(spriteName);
        }
    }

    private static Sprite LoadFromResources(string spriteName)
    {
        Sprite direct = Resources.Load<Sprite>($"Office/{spriteName}");
        if (direct != null)
            return direct;

        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Office"))
        {
            if (sprite.name == spriteName)
                return sprite;
        }

        foreach (Sprite sprite in Resources.LoadAll<Sprite>("Cutscene"))
        {
            if (sprite.name == spriteName)
                return sprite;
        }

        return null;
    }
}
