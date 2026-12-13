using UnityEngine;

/// <summary>Спрайты для меню (Resources).</summary>
public static class MenuSprites
{
    private static Sprite menuBackground;

    public static Sprite MenuBackground
    {
        get
        {
            if (menuBackground == null)
            {
                menuBackground = LoadSpriteExact("building")
                    ?? PixelSpriteLibrary.GetFull("Cutscene/building", 100f);
            }

            return menuBackground;
        }
    }

    private static Sprite LoadSpriteExact(string exactName)
    {
        string[] folders = { "Cutscene", "Hospital", "Office" };
        foreach (string folder in folders)
        {
            foreach (Sprite sprite in Resources.LoadAll<Sprite>(folder))
            {
                if (sprite != null && sprite.name == exactName)
                    return sprite;
            }
        }

        return null;
    }
}
