using System.Collections.Generic;
using UnityEngine;

public static class PixelSpriteLibrary
{
    public const float PixelsPerUnit = 32f;

    private static readonly Dictionary<string, Sprite> Cache = new();

    public static Sprite GetCell(string resourcePath, int col, int row, int columns, int rows, float ppu = PixelsPerUnit)
    {
        string key = $"{resourcePath}_{col}_{row}_{columns}_{rows}_{ppu}";
        if (Cache.TryGetValue(key, out Sprite cached))
            return cached;

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
            return null;

        float cellW = texture.width / (float)columns;
        float cellH = texture.height / (float)rows;
        var rect = new Rect(col * cellW, texture.height - (row + 1) * cellH, cellW, cellH);
        Sprite sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), ppu);
        Cache[key] = sprite;
        return sprite;
    }

    public static Sprite GetFull(string resourcePath, float ppu = PixelsPerUnit)
    {
        string key = resourcePath + "_full_" + ppu;
        if (Cache.TryGetValue(key, out Sprite cached))
            return cached;

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
            return null;

        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), ppu);
        Cache[key] = sprite;
        return sprite;
    }

    public static void ClearCache() => Cache.Clear();
}
