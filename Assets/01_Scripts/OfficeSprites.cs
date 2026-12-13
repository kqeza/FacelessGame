using UnityEngine;

public static class OfficeSprites
{
    private static Sprite _dialogPanel5;
    private static Sprite _bus;

    public static Sprite DialogPanel5
    {
        get
        {
            if (_dialogPanel5 == null)
                _dialogPanel5 = FindSprite("DialogPanel_5");
            return _dialogPanel5;
        }
    }

    public static Sprite Bus
    {
        get
        {
            if (_bus == null)
                _bus = FindSprite("bus") ?? FindSprite("bus_0");
            return _bus;
        }
    }

    private static Sprite FindSprite(string exactName)
    {
        OfficeSpriteBank bank = OfficeSpriteBank.Instance;
        if (bank != null)
        {
            if (exactName == "DialogPanel_5" && bank.phoneDialogPanel != null && bank.phoneDialogPanel.name == "DialogPanel_5")
                return bank.phoneDialogPanel;
            if ((exactName == "bus" || exactName == "bus_0") && bank.busSprite != null)
                return bank.busSprite;
        }

        string[] folders = { "Office", "Cutscene", string.Empty };
        foreach (string folder in folders)
        {
            Sprite[] sprites = string.IsNullOrEmpty(folder)
                ? Resources.LoadAll<Sprite>(string.Empty)
                : Resources.LoadAll<Sprite>(folder);

            foreach (Sprite sprite in sprites)
            {
                if (sprite != null && sprite.name == exactName)
                    return sprite;
            }
        }

        if (exactName == "bus" || exactName == "bus_0")
            return PixelSpriteLibrary.GetFull("Cutscene/bus", 100f);

        Debug.LogWarning($"[OfficeSprites] Не найден спрайт: {exactName}");
        return null;
    }
}
