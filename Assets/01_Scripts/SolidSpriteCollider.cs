using UnityEngine;

/// <summary>
/// Твёрдый BoxCollider2D по спрайту. Размер в ЛОКАЛЬНЫХ единицах — scale объекта учитывается самим Transform.
/// </summary>
[DisallowMultipleComponent]
public class SolidSpriteCollider : MonoBehaviour
{
    [SerializeField] private float padding = 1.05f;
    [SerializeField] private bool fitToSprite = true;

    private void Awake()
    {
        EnsureSolidCollider();
    }

    public void EnsureSolidCollider()
    {
        BoxCollider2D col = FindOrCreateSolidCollider();
        if (col == null)
            return;

        if (!fitToSprite)
            return;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null)
            return;

        FitColliderToSprite(col, sr, padding);
    }

    public static void EnsureForInteractables(Transform root)
    {
        if (root == null)
            return;

        foreach (IInteractable interactable in root.GetComponentsInChildren<IInteractable>(true))
        {
            if (interactable is not MonoBehaviour mb)
                continue;

            SolidSpriteCollider existing = mb.GetComponent<SolidSpriteCollider>();
            if (existing == null)
                existing = mb.gameObject.AddComponent<SolidSpriteCollider>();
            else
                existing.EnsureSolidCollider();
        }
    }

    private BoxCollider2D FindOrCreateSolidCollider()
    {
        foreach (BoxCollider2D col in GetComponents<BoxCollider2D>())
        {
            if (!col.isTrigger)
                return col;
        }

        BoxCollider2D created = gameObject.AddComponent<BoxCollider2D>();
        created.isTrigger = false;
        return created;
    }

    private static void FitColliderToSprite(BoxCollider2D col, SpriteRenderer sr, float pad)
    {
        Bounds b = sr.sprite.bounds;
        col.size = (Vector2)b.size * pad;
        col.offset = b.center;
    }
}
