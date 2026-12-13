#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class OfficeSpriteBankMenu
{
    private const string BankPath = "Assets/Resources/OfficeSpriteBank.asset";

    [MenuItem("Faceless/Обновить банк спрайтов (звонки + катсцена)")]
    public static void RebuildSpriteBank()
    {
        OfficeSpriteBank bank = AssetDatabase.LoadAssetAtPath<OfficeSpriteBank>(BankPath);
        if (bank == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");

            bank = ScriptableObject.CreateInstance<OfficeSpriteBank>();
            AssetDatabase.CreateAsset(bank, BankPath);
        }

        bank.phoneDialogPanel = LoadSlice("Assets/02_Sprites/Office/DialogPanel.png", "DialogPanel_5")
                                ?? LoadSlice("Assets/Resources/Office/DialogPanel.png", "DialogPanel_5");
        bank.phoneHandset = LoadSlice("Assets/02_Sprites/TopDownHouse_SmallItems.png", "Phone");
        bank.phoneEarIcon = LoadSlice("Assets/02_Sprites/Office/Objects.png", "Objects_8")
                            ?? LoadSlice("Assets/02_Sprites/Office/DialogPanel.png", "DialogPanel_3");
        bank.phoneRecordButton = LoadSlice("Assets/02_Sprites/Office/DialogPanel.png", "DialogPanel_6")
                                 ?? LoadSlice("Assets/02_Sprites/Office/Objects.png", "Objects_4");
        bank.phoneRecordGlow = LoadSlice("Assets/02_Sprites/Office/DialogPanel.png", "DialogPanel_6");

        bank.heroineFace = LoadSlice("Assets/02_Sprites/photo_2026-01-26_22-19-22-Photoroom.png", "PersFace");
        bank.windowFrame = LoadSlice("Assets/02_Sprites/TopDownHouse_DoorsAndWindows.png", "TopDownHouse_DoorsAndWindows_4")
                           ?? LoadSlice("Assets/02_Sprites/TopDownHouse_DoorsAndWindows.png", "TopDownHouse_DoorsAndWindows_0");
        bank.windowGlass = LoadSlice("Assets/02_Sprites/TopDownHouse_DoorsAndWindows.png", "TopDownHouse_DoorsAndWindows_5")
                           ?? LoadSlice("Assets/02_Sprites/Office/DialogPanel.png", "DialogPanel_1");

        bank.busSprite = LoadSlice("Assets/02_Sprites/Office/bus.png", "bus_0")
                         ?? LoadFirst("Assets/Resources/Cutscene/bus.png");
        bank.buildingSprite = LoadFirst("Assets/Resources/Cutscene/building.png");

        EditorUtility.SetDirty(bank);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Банк спрайтов",
            "OfficeSpriteBank обновлён:\n" +
            $"• Панель звонка: {(bank.phoneDialogPanel != null ? bank.phoneDialogPanel.name : "нет")}\n" +
            $"• Телефон: {(bank.phoneHandset != null ? bank.phoneHandset.name : "нет")}\n" +
            $"• Лицо (PersFace): {(bank.heroineFace != null ? bank.heroineFace.name : "нет")}\n" +
            $"• Окно: {(bank.windowFrame != null ? bank.windowFrame.name : "нет")}",
            "OK");
    }

    private static Sprite LoadSlice(string texturePath, string sliceName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
        foreach (Object asset in assets)
        {
            if (asset is Sprite sprite && sprite.name == sliceName)
                return sprite;
        }

        return null;
    }

    private static Sprite LoadFirst(string texturePath)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
        foreach (Object asset in assets)
        {
            if (asset is Sprite sprite)
                return sprite;
        }

        return null;
    }
}
#endif
