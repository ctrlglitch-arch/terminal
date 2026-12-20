
using UnityEngine;
using TMPro;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    [Header("Interaction UI")]
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private TMP_Text actionText;

    [SerializeField] private string defaultActionText = "[E] Pick";

    private Interactable currentInteractable;

    private void Awake()
    {
        // The proximity UI must never be visible at game start.
        HideInteractionUI();
    }

    private void Update()
    {
        FindNearestInteractable();

        if (currentInteractable == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();

            // Refresh in case the interaction made the object unavailable.
            FindNearestInteractable();
        }
    }

    private void FindNearestInteractable()
    {
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(
    transform.position,
    interactionRadius,
    interactableLayers
);
if (nearbyObjects.Length > 0)
{
    foreach (Collider2D col in nearbyObjects)
    {
        Interactable obj = col.GetComponentInParent<Interactable>();

        Debug.Log(
            "Detected: " + col.name +
            " | Interactable: " + (obj != null) +
            " | CanInteract: " + (obj != null && obj.CanInteract)
        );
    }
}

        Interactable nearestInteractable = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D nearbyObject in nearbyObjects)
        {
            if (nearbyObject == null)
                continue;

            Interactable interactable =
                nearbyObject.GetComponentInParent<Interactable>();

            if (interactable == null || !interactable.CanInteract)
                continue;

            float distance = interactable.DistanceFrom(transform);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestInteractable = interactable;
            }
        }

        currentInteractable = nearestInteractable;

        if (currentInteractable != null)
            ShowInteractionUI(currentInteractable);
        else
            HideInteractionUI();
    }

    private void ShowInteractionUI(Interactable interactable)
    {
        if (interactionPanel != null &&
            !interactionPanel.activeSelf)
        {
            interactionPanel.SetActive(true);
        }

        if (interactionText != null)
            interactionText.text = interactable.InteractionPrompt;

        if (actionText != null)
            actionText.text = defaultActionText;
    }

    private void HideInteractionUI()
    {
        if (interactionPanel != null &&
            interactionPanel.activeSelf)
        {
            interactionPanel.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
