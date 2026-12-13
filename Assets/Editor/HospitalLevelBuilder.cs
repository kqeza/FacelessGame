#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class HospitalLevelBuilder
{
    private const string SheetA = "Assets/02_Sprites/Hospital/hospital_sprites_A_er.png";
    private const string SheetB = "Assets/02_Sprites/Hospital/hospital_sprites_B_ward214.png";

    private const float EnvScale = 330f;

    private static readonly Vector2 RoomMin = new(410f, 195f);
    private static readonly Vector2 RoomMax = new(690f, 315f);
    private static readonly Vector2 RoomCenter = new(550f, 255f);

    public static void Build(GameObject levelRoot)
    {
        ClearGenerated(levelRoot.transform);

        Sprite floorA = LoadSprite(SheetA, "floor_white_01");
        Sprite floorB = LoadSprite(SheetA, "floor_white_02");
        Sprite wall = LoadSprite(SheetA, "wall_white");
        Sprite light = LoadSprite(SheetA, "ceiling_light_glare");

        Sprite bedMain = LoadSprite(SheetB, "bed_hospital_main");
        Sprite bedEmpty = LoadSprite(SheetB, "bed_hospital_empty");
        Sprite nightstand = LoadSprite(SheetB, "nightstand");
        Sprite window = LoadSprite(SheetB, "window_frame");
        Sprite door = LoadSprite(SheetB, "door_hospital");
        Sprite chair = LoadSprite(SheetB, "chair");

        Transform floorRoot = CreateChild(levelRoot.transform, "Hospital_Floor");
        Transform wallRoot = CreateChild(levelRoot.transform, "Hospital_Walls");
        Transform propsRoot = CreateChild(levelRoot.transform, "Hospital_Props");

        BuildFloorLargeTiles(floorRoot, floorA, floorB);
        BuildWallsScaled(wallRoot, wall);

        PlaceProp(propsRoot, "CeilingLight", light, new Vector3(550f, 302f, 0f), 1, EnvScale * 0.55f);
        PlaceProp(propsRoot, "Bed_Empty", bedEmpty, new Vector3(535f, 252f, 0f), 4, EnvScale);
        PlaceProp(propsRoot, "Chair", chair, new Vector3(585f, 215f, 0f), 5, EnvScale * 0.75f);

        Transform interactables = levelRoot.transform.Find("Hospital_Interactables");
        if (interactables == null)
        {
            GameObject go = new GameObject("Hospital_Interactables");
            go.transform.SetParent(levelRoot.transform, false);
            interactables = go.transform;
        }

        AttachScaledVisual(interactables.Find("Hospital_Bed"), bedMain, 4);
        AttachScaledVisual(interactables.Find("Hospital_Chart"), nightstand, 5);
        AttachScaledVisual(interactables.Find("Hospital_Window"), window, 6);
        AttachScaledVisual(interactables.Find("Hospital_Door"), door, 6);

        FitCollider(interactables.Find("Hospital_Bed")?.gameObject, bedMain, 1.05f);
        FitCollider(interactables.Find("Hospital_Chart")?.gameObject, nightstand, 1.1f);
        FitCollider(interactables.Find("Hospital_Window")?.gameObject, window, 1.05f);
        FitCollider(interactables.Find("Hospital_Door")?.gameObject, door, 1.05f);

        Debug.Log("[HospitalLevelBuilder] Палата 214: EnvScale=" + EnvScale + ", комната " + RoomMin + "…" + RoomMax);
    }

    private static void ClearGenerated(Transform levelRoot)
    {
        DestroyChild(levelRoot, "Hospital_Floor");
        DestroyChild(levelRoot, "Hospital_Walls");
        DestroyChild(levelRoot, "Hospital_Props");
    }

    private static void DestroyChild(Transform parent, string name)
    {
        Transform child = parent.Find(name);
        if (child != null)
            Object.DestroyImmediate(child.gameObject);
    }

    private static Transform CreateChild(Transform parent, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    private static void BuildFloorLargeTiles(Transform root, Sprite a, Sprite b)
    {
        if (a == null)
            return;

        float halfW = (RoomMax.x - RoomMin.x) * 0.25f;
        float halfH = (RoomMax.y - RoomMin.y) * 0.25f;
        Vector3[] centers =
        {
            new(RoomCenter.x - halfW, RoomCenter.y - halfH, 0),
            new(RoomCenter.x + halfW, RoomCenter.y - halfH, 0),
            new(RoomCenter.x - halfW, RoomCenter.y + halfH, 0),
            new(RoomCenter.x + halfW, RoomCenter.y + halfH, 0)
        };

        for (int i = 0; i < centers.Length; i++)
        {
            Sprite tile = (i & 1) == 0 ? a : (b != null ? b : a);
            PlaceProp(root, $"Floor_Q{i}", tile, centers[i], 0, EnvScale);
        }
    }

    private static void BuildWallsScaled(Transform root, Sprite wallSprite)
    {
        if (wallSprite == null)
            return;

        float midX = RoomCenter.x;
        float midY = RoomCenter.y;
        float width = RoomMax.x - RoomMin.x;
        float height = RoomMax.y - RoomMin.y;

        PlaceWallBar(root, "Wall_Bottom", new Vector3(midX, RoomMin.y, 0), EnvScale * 1.1f, EnvScale * 0.35f, wallSprite);
        PlaceWallBar(root, "Wall_Top", new Vector3(midX, RoomMax.y, 0), EnvScale * 1.1f, EnvScale * 0.35f, wallSprite);

        PlaceWallBar(root, "Wall_Left", new Vector3(RoomMin.x, midY, 0), EnvScale * 0.2f, EnvScale * 0.9f, wallSprite);

        float doorY = 235f;
        float doorGap = 45f;
        float topH = RoomMax.y - (doorY + doorGap * 0.5f);
        float botH = (doorY - doorGap * 0.5f) - RoomMin.y;
        float topY = doorY + doorGap * 0.5f + topH * 0.5f;
        float botY = RoomMin.y + botH * 0.5f;

        PlaceWallBar(root, "Wall_Right_Top", new Vector3(RoomMax.x, topY, 0), EnvScale * 0.2f, EnvScale * (topH / height), wallSprite);
        PlaceWallBar(root, "Wall_Right_Bot", new Vector3(RoomMax.x, botY, 0), EnvScale * 0.2f, EnvScale * (botH / height), wallSprite);
    }

    private static void PlaceWallBar(Transform root, string name, Vector3 pos, float scaleX, float scaleY, Sprite sprite)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(root, false);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        if (sprite != null)
        {
            Vector2 size = Vector2.Scale(sprite.bounds.size, go.transform.localScale);
            col.size = size;
            col.offset = Vector2.Scale(sprite.bounds.center, go.transform.localScale);
        }
    }

    private static GameObject PlaceProp(Transform root, string name, Sprite sprite, Vector3 pos, int order, float scaleMul)
    {
        if (sprite == null)
            return null;

        GameObject go = new GameObject(name);
        go.transform.SetParent(root, false);
        go.transform.position = pos;
        if (scaleMul > 0f)
            go.transform.localScale = Vector3.one * scaleMul;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return go;
    }

    private static void AttachScaledVisual(Transform target, Sprite sprite, int order)
    {
        if (target == null || sprite == null)
            return;

        target.localScale = Vector3.one * EnvScale;

        SpriteRenderer sr = target.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = target.gameObject.AddComponent<SpriteRenderer>();

        sr.sprite = sprite;
        sr.sortingOrder = order;
    }

    private static void FitCollider(GameObject go, Sprite sprite, float padding)
    {
        if (go == null)
            return;

        BoxCollider2D col = go.GetComponent<BoxCollider2D>();
        if (col == null)
            col = go.AddComponent<BoxCollider2D>();

        col.isTrigger = true;

        if (sprite != null)
        {
            col.size = sprite.bounds.size * padding;
            col.offset = sprite.bounds.center;
        }
        else
        {
            col.size = new Vector2(60f, 60f);
        }
    }

    private static Sprite LoadSprite(string texturePath, string spriteName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
        foreach (Object asset in assets)
        {
            if (asset is Sprite sprite && sprite.name == spriteName)
                return sprite;
        }

        Debug.LogWarning($"[HospitalLevelBuilder] Спрайт не найден: {spriteName} в {texturePath}");
        return null;
    }
}
#endif
