using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRadius = 90f;
    private IInteractable currentTarget = null;

    void Update()
    {
        IInteractable newTarget = FindNearest();

        if (newTarget != currentTarget)
        {
            currentTarget = newTarget;

            if (currentTarget != null)
                UIManager.Instance?.ShowInteractionPrompt($"[E] {currentTarget.GetPrompt()}");
            else
                UIManager.Instance?.HideInteractionPrompt();
        }
        else if (currentTarget != null)
        {
            UIManager.Instance?.ShowInteractionPrompt($"[E] {currentTarget.GetPrompt()}");
        }

        if (currentTarget != null && Input.GetKeyDown(KeyCode.E))
            currentTarget.Interact();
    }

    private IInteractable FindNearest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRadius);

        IInteractable best = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            var interactables = hit.GetComponentsInParent<IInteractable>();
            foreach (var inter in interactables)
            {
                if (inter is IInteractionAvailability availability && !availability.IsInteractionAvailable())
                    continue;

                Vector2 closestPoint = hit.ClosestPoint(transform.position);
                float dist = Vector2.Distance(transform.position, closestPoint);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = inter;
                }
            }
        }

        return best;
    }
}
