using UnityEditor;
using UnityEngine;
using System.IO;

public static class HospitalSpriteMakeTransparent
{
    private const string MenuPath = "Faceless/Сделать фон спрайтов прозрачным (Hospital)";

    [MenuItem(MenuPath)]
    private static void MakeHospitalSpritesBackgroundTransparent()
    {
        var spriteFolder = "Assets/02_Sprites/Hospital";
        var guids = AssetDatabase.FindAssets("hospital_sprites_ t:Texture2D", new[] { spriteFolder });

        if (guids.Length == 0)
        {
            Debug.LogWarning("[HospitalSpriteMakeTransparent] Не нашёл файлов hospital_sprites_*.png в " + spriteFolder);
            return;
        }

        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null)
            {
                Debug.LogWarning("[HospitalSpriteMakeTransparent] Не удалось загрузить текстуру: " + path);
                continue;
            }

            MakeTextureBackgroundTransparent(path, tex);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[HospitalSpriteMakeTransparent] Готово. Фон hospital_sprites_* стал прозрачным (по ключевому цвету).");
    }

    private static void MakeTextureBackgroundTransparent(string assetPath, Texture2D original)
    {
        // Делаем копию в память с Read/Write
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("[HospitalSpriteMakeTransparent] Не TextureImporter: " + assetPath);
            return;
        }

        if (!importer.isReadable || importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.isReadable = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (tex == null)
        {
            Debug.LogWarning("[HospitalSpriteMakeTransparent] Не удалось перечитать текстуру: " + assetPath);
            return;
        }

        var width = tex.width;
        var height = tex.height;
        var pixels = tex.GetPixels32();

        var keyColor = pixels[0];

        for (int i = 0; i < pixels.Length; i++)
        {
            if (ColorsClose(pixels[i], keyColor))
            {
                pixels[i] = new Color32(0, 0, 0, 0);
            }
        }

        var newTex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        newTex.SetPixels32(pixels);
        newTex.Apply();

        var pngBytes = newTex.EncodeToPNG();
        File.WriteAllBytes(assetPath, pngBytes);
        Object.DestroyImmediate(newTex);

        importer.isReadable = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();

        Debug.Log("[HospitalSpriteMakeTransparent] Обработан: " + assetPath + " (ключевой цвет: " + keyColor + ")");
    }

    private static bool ColorsClose(Color32 a, Color32 b, int threshold = 8)
    {
        return
            Mathf.Abs(a.r - b.r) <= threshold &&
            Mathf.Abs(a.g - b.g) <= threshold &&
            Mathf.Abs(a.b - b.b) <= threshold;
    }
}

