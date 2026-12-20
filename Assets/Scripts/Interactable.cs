
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private string interactionPrompt = "Interact";
    [SerializeField] private bool canInteract = true;

    [Header("Interaction Events")]
    [SerializeField] private UnityEvent onFirstInteract;
    [SerializeField] private UnityEvent onInteract;

    private bool hasInteracted = false;

    public string InteractionPrompt => interactionPrompt;
    public bool CanInteract => canInteract;

    public float DistanceFrom(Transform player)
    {
        return Vector2.Distance(player.position, transform.position);
    }

    public void Interact()
    {
        if (!canInteract)
            return;

        if (!hasInteracted)
        {
            hasInteracted = true;
            onFirstInteract?.Invoke();
        }

        Debug.Log(gameObject.name + " was interacted with!");

        onInteract?.Invoke();
    }

    public void SetCanInteract(bool value)
    {
        canInteract = value;
    }

    public void SetPrompt(string prompt)
    {
        if (!string.IsNullOrWhiteSpace(prompt))
            interactionPrompt = prompt;
    }

    public void AddInteractListener(UnityAction action)
    {
        if (onInteract == null)
            onInteract = new UnityEvent();

        onInteract.AddListener(action);
    }
}
