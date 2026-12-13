using UnityEngine;

public static class OfficePlayerLock
{
    private const RigidbodyConstraints2D DefaultConstraints = RigidbodyConstraints2D.FreezeRotation;

    private static int lockCount;
    private static RigidbodyConstraints2D? savedConstraints;
    private static Vector3? pinnedWorldPosition;

    public static bool IsLocked => lockCount > 0;

    public static void Lock()
    {
        LockAt(null);
    }

    /// <summary>Заморозить игрока. Если передана точка — удерживать её только на время этой блокировки.</summary>
    public static void LockAt(Vector3? worldPosition)
    {
        if (lockCount == 0)
        {
            pinnedWorldPosition = worldPosition;
            savedConstraints = null;
        }

        lockCount++;
        Apply();
    }

    public static void Unlock()
    {
        lockCount = Mathf.Max(0, lockCount - 1);

        if (lockCount == 0)
        {
            pinnedWorldPosition = null;
            RestorePhysics();
        }

        Apply();
    }

    public static void ForceUnlock()
    {
        lockCount = 0;
        pinnedWorldPosition = null;
        RestorePhysics();
        Apply();
    }

    public static void ResetAll()
    {
        lockCount = 0;
        pinnedWorldPosition = null;
        RestorePhysics();
        Apply();
    }

    private static void RestorePhysics()
    {
        PlayerController controller = Object.FindFirstObjectByType<PlayerController>();
        if (controller == null)
        {
            savedConstraints = null;
            return;
        }

        Rigidbody2D rb = controller.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            savedConstraints = null;
            return;
        }

        rb.constraints = savedConstraints ?? DefaultConstraints;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = true;
        rb.WakeUp();
        savedConstraints = null;
    }

    private static void Apply()
    {
        PlayerController controller = Object.FindFirstObjectByType<PlayerController>();
        PlayerInteraction interaction = Object.FindFirstObjectByType<PlayerInteraction>();

        if (controller != null)
            controller.enabled = !IsLocked;

        if (interaction != null)
            interaction.enabled = !IsLocked;

        if (controller == null)
            return;

        Rigidbody2D rb = controller.GetComponent<Rigidbody2D>();
        if (rb == null)
            return;

        if (IsLocked)
        {
            if (savedConstraints == null)
                savedConstraints = rb.constraints;

            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            if (pinnedWorldPosition.HasValue)
                controller.transform.position = pinnedWorldPosition.Value;
        }
    }
}
