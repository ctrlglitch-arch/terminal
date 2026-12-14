using UnityEngine;
using UnityEngine.Events;

// Add to anything that needs an item (doors, panels, the driver's cabin).
// In the Interactable's "On Interact" event, pick ItemLock > TryUnlock().
// Hook DoorRattle.Rattle() into "On Locked" for the locked feedback.
public class ItemLock : MonoBehaviour
{
    [SerializeField] private string requiredItemId = "cabin_key";
    [SerializeField] private bool consumeItem = true;
    [SerializeField] private UnityEvent onUnlocked;
    [SerializeField] private UnityEvent onLocked;

    private bool unlocked;

    public void TryUnlock()
    {
        if (unlocked) return;

        if (Inventory.Instance != null && Inventory.Instance.Has(requiredItemId))
        {
            unlocked = true;
            if (consumeItem) Inventory.Instance.Remove(requiredItemId);
            Debug.Log(name + " unlocked");
            onUnlocked?.Invoke();
        }
        else
        {
            Debug.Log(name + " is locked");
            onLocked?.Invoke();
        }
    }
}
