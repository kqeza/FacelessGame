using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [Header("Спрайты по направлениям")]
    public Sprite spriteDown;   // вниз (по умолчанию)
    public Sprite spriteUp;     // вверх
    public Sprite spriteLeft;   // влево
    public Sprite spriteRight;  // вправо

    [Header("Настройки")]
    public float idleThreshold = 0.1f; // чувствительность

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Vector2 lastDirection = Vector2.down; // начальное направление

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(); // ищем на дочернем объекте
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        rb = GetComponent<Rigidbody2D>();

        // Устанавливаем начальный спрайт
        if (spriteDown != null)
            spriteRenderer.sprite = spriteDown;
    }

    void Update()
    {
        if (rb == null) return;

        Vector2 velocity = rb.linearVelocity;

        // Если персонаж стоит — оставляем последнее направление
        if (velocity.magnitude < idleThreshold)
        {
            return;
        }

        // Определяем главное направление
        if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y))
        {
            // Движение по горизонтали
            if (velocity.x > 0)
            {
                lastDirection = Vector2.right;
                if (spriteRight != null) spriteRenderer.sprite = spriteRight;
            }
            else
            {
                lastDirection = Vector2.left;
                if (spriteLeft != null) spriteRenderer.sprite = spriteLeft;
            }
        }
        else
        {
            // Движение по вертикали
            if (velocity.y > 0)
            {
                lastDirection = Vector2.up;
                if (spriteUp != null) spriteRenderer.sprite = spriteUp;
            }
            else
            {
                lastDirection = Vector2.down;
                if (spriteDown != null) spriteRenderer.sprite = spriteDown;
            }
        }
    }

    // Метод для принудительной смены направления (если нужно)
    public void SetDirection(Vector2 direction)
    {
        lastDirection = direction.normalized;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0 && spriteRight != null) spriteRenderer.sprite = spriteRight;
            else if (spriteLeft != null) spriteRenderer.sprite = spriteLeft;
        }
        else
        {
            if (direction.y > 0 && spriteUp != null) spriteRenderer.sprite = spriteUp;
            else if (spriteDown != null) spriteRenderer.sprite = spriteDown;
        }
    }
}