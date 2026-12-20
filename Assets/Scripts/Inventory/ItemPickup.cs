
using UnityEngine;
using UnityEngine.Events;

public class ItemPickup : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private ItemData item;
    [SerializeField] private bool givesBag = false;
    [SerializeField] private bool hideAfterPickup = true;

    [Header("Pickup Events")]
    [SerializeField] private UnityEvent onPickedUp;

    private bool taken;
    private bool destroyOnPickup;

    public void SetupDropped(ItemData newItem)
    {
        item = newItem;
        destroyOnPickup = true;
        taken = false;
    }

    public void Pickup()
    {
        Inventory inv = Inventory.Instance;

        if (taken || inv == null)
            return;

        if (givesBag)
            inv.UnlockBag();

        if (item != null)
        {
            if (!inv.HasBag)
            {
                Debug.Log("You need a bag to carry " + item.displayName);
                return;
            }

            if (!inv.Add(item, gameObject))
            {
                Debug.Log("Bag is full.");
                return;
            }

            Debug.Log("Picked up " + item.displayName);
        }

        taken = true;

        onPickedUp?.Invoke();

        Interactable interactable = GetComponent<Interactable>();

        if (interactable != null)
            interactable.SetCanInteract(false);

        if (destroyOnPickup)
        {
            // The inventory has the ItemData already.
            // The destroyed object will be recreated when dropped.
            Destroy(gameObject);
        }
        else if (hideAfterPickup)
        {
            // Keep the original object so it can be restored at a new location.
            gameObject.SetActive(false);
        }
    }

    public void ResetForDrop()
    {
        taken = false;
        destroyOnPickup = false;

        Interactable interactable = GetComponent<Interactable>();

        if (interactable != null)
            interactable.SetCanInteract(true);
    }
}
