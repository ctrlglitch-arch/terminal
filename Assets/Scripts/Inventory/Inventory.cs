using System;
using UnityEngine;
using UnityEngine.Events;

// One per scene (empty GameObject called "Inventory").
// The player has NO bag at the start. Picking up an ItemPickup with
// "Gives Bag" ticked unlocks the slots.
// Controls (after you have the bag):
//   1 / 2 (or mouse wheel) = choose slot
//   G                      = drop the item in the chosen slot
public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [SerializeField] private int maxSlots = 2;
    [SerializeField] private bool hasBag = false;
    [SerializeField] private KeyCode dropKey = KeyCode.G;
    [SerializeField] private string dropLayer = "Midground";

    private ItemData[] slots;
    private GameObject[] slotObjects;
    private int selected;
    private Transform player;

    public bool HasBag => hasBag;
    public int MaxSlots => maxSlots;
    public int SelectedIndex => selected;
    public event Action OnChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        int count = Mathf.Max(1, maxSlots);
        slots = new ItemData[count];
        slotObjects = new GameObject[count];
    }

    void Start()
    {
        var interactor = FindFirstObjectByType<PlayerInteractor>();
        if (interactor != null) player = interactor.transform;
    }

    void Update()
    {
        if (!hasBag) return;

        for (int i = 0; i < slots.Length && i < 9; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) Select(i);

        float scroll = Input.mouseScrollDelta.y;
        if (scroll > 0f) Select((selected - 1 + slots.Length) % slots.Length);
        else if (scroll < 0f) Select((selected + 1) % slots.Length);

        if (Input.GetKeyDown(dropKey)) DropSelected();
    }

    public ItemData GetSlot(int index)
    {
        if (slots == null || index < 0 || index >= slots.Length) return null;
        return slots[index];
    }

    public void UnlockBag()
    {
        if (hasBag) return;
        hasBag = true;
        Debug.Log("Got the bag! " + slots.Length + " slots unlocked.");
        OnChanged?.Invoke();
    }

    public void Select(int index)
    {
        if (index < 0 || index >= slots.Length || index == selected) return;
        selected = index;
        OnChanged?.Invoke();
    }

    public bool Add(ItemData item, GameObject worldObject = null)
    {
        if (!hasBag || item == null) return false;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = item;
                slotObjects[i] = worldObject;
                OnChanged?.Invoke();
                return true;
            }
        }
        return false; // full
    }

    public bool Has(string itemId)
    {
        foreach (var s in slots)
            if (s != null && s.itemId == itemId) return true;
        return false;
    }

    public bool Remove(string itemId)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].itemId == itemId)
            {
                slots[i] = null;
                if (slotObjects[i] != null)
                {
                    Destroy(slotObjects[i]);
                    slotObjects[i] = null;
                }
                OnChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    public void DropSelected()
    {
        ItemData item = slots[selected];
        if (item == null) { Debug.Log("Nothing in this slot"); return; }

        GameObject worldObj = slotObjects[selected];
        slots[selected] = null;
        slotObjects[selected] = null;
        OnChanged?.Invoke();
        if (worldObj != null) { 
            DropExisting(worldObj);
        } else 
            SpawnDropped(item);
        Debug.Log("Dropped " + item.displayName);
    }

    // Builds a pickable object on the floor next to the player.
    void SpawnDropped(ItemData item)
    {
        Vector3 pos = player != null ? player.position + new Vector3(0.7f, 0.2f, 0f) : transform.position;

        var go = new GameObject("Dropped " + item.displayName);
        go.transform.position = pos;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = item.icon != null ? item.icon : DefaultSprite();
        sr.sortingLayerName = dropLayer;
        sr.sortingOrder = 10;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = false;

        var rb = go.AddComponent<Rigidbody2D>();
        var playerRb = player.GetComponent<Rigidbody2D>();
        rb.gravityScale = playerRb != null ? playerRb.gravityScale : 1f;
        rb.freezeRotation = true;

        foreach (var slot in player.GetComponentsInChildren<Collider2D>()) {
            Physics2D.IgnoreCollision(col, slot, true);
        }


        var interactable = go.AddComponent<Interactable>();
        var pickup = go.AddComponent<ItemPickup>();
        pickup.SetupDropped(item);

        interactable.SetPrompt("[e] pick up" + item.displayName);
        interactable.AddInteractListener(pickup.Pickup);
    }


    void DropExisting(GameObject obj)
    {
        Vector3 pos = player != null ? player.position + new Vector3(0f, 0.2f, 0f) : transform.position;

        obj.transform.SetParent(null, true);
        obj.transform.position = pos;

        int interactableLayer = LayerMask.NameToLayer("Interactable");
        if (interactableLayer != -1)
            obj.layer = interactableLayer;

        var col = obj.GetComponent<Collider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.isTrigger = false;

        var rb = obj.GetComponent<Rigidbody2D>();
        if (rb == null) rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        var playerRb = player != null ? player.GetComponent<Rigidbody2D>() : null;
        rb.gravityScale = playerRb != null ? playerRb.gravityScale : 1f;
        rb.freezeRotation = true;

        var pickup = obj.GetComponent<ItemPickup>();
        if (pickup != null) pickup.ResetForDrop();

        obj.SetActive(true);
    }

    static Sprite defaultSprite;
    static Sprite DefaultSprite()
    {
        if (defaultSprite != null) return defaultSprite;
        var tex = new Texture2D(16, 16);
        var px = new Color[16 * 16];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(1f, 0.85f, 0.3f, 1f);
        tex.SetPixels(px);
        tex.Apply();
        defaultSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 32f);
        return defaultSprite;
    }
}
