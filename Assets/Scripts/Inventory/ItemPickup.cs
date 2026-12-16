using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

// Add next to an Interactable. In the Interactable's "On Interact" event,
// pick ItemPickup > Pickup().
// Tick "Gives Bag" on the Backpack: picking it up unlocks the inventory.
public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField] private bool givesBag = false;
    [SerializeField] private bool hideAfterPickup = true;
    [SerializeField] private UnityEvent onPickedUp;   // sound, message, etc.

    private bool taken;
    private bool destroyOnPickup;

    // Used by Inventory when an item is dropped on the floor.
    public void SetupDropped(ItemData newItem)
    {
        item = newItem;
        destroyOnPickup = true;
    }

    public void Pickup()
    {
        var inv = Inventory.Instance;
        if (taken || inv == null) return;

        if (givesBag) inv.UnlockBag();

        if (item != null)
        {
            if (!inv.HasBag) { Debug.Log("You need a bag to carry " + item.displayName); return; }
            if (!inv.Add(item, gameObject)) { Debug.Log("Bag is full"); return; }
            Debug.Log("Picked up " + item.displayName);
        }

        taken = true;
        onPickedUp?.Invoke();

        var interactable = GetComponent<Interactable>();
        if (interactable != null) interactable.SetCanInteract(false);

        if (destroyOnPickup) Destroy(gameObject);
        else if (hideAfterPickup) gameObject.SetActive(false);

       
    }
    public void ResetForDrop()
    {
        taken = false;
        destroyOnPickup = false;
        var interactable = GetComponent<Interactable>();
        if (interactable != null)
        {
            interactable.SetCanInteract(true);
        }
    }
}
