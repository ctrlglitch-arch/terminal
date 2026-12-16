using System;
using System.Reflection;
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

    private ItemData[] slots;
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
        slots = new ItemData[Mathf.Max(1, maxSlots)];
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

    public bool Add(ItemData item)
    {
        if (!hasBag || item == null) return false;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = item;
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

        slots[selected] = null;
        OnChanged?.Invoke();
        SpawnDropped(item);
        Debug.Log("Dropped " + item.displayName);
    }

    // Builds a pickable object on the floor next to the player.
    void SpawnDropped(ItemData item)
    {
        Vector3 pos = player != null ? player.position + new Vector3(0.7f, 0f, 0f) : transform.position;

        var go = new GameObject("Dropped " + item.displayName);
        go.transform.position = pos;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = item.icon != null ? item.icon : DefaultSprite();
        sr.sortingOrder = 10;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        var interactable = go.AddComponent<Interactable>();
        var pickup = go.AddComponent<ItemPickup>();
        pickup.SetupDropped(item);

        // Interactable keeps its events private, so connect them here.
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        FieldInfo evField = typeof(Interactable).GetField("onInteract", flags);
        if (evField != null)
        {
            var ev = evField.GetValue(interactable) as UnityEvent;
            if (ev == null) { ev = new UnityEvent(); evField.SetValue(interactable, ev); }
            ev.AddListener(pickup.Pickup);
        }
        else Debug.LogWarning("Could not hook dropped item to Interactable");

        FieldInfo promptField = typeof(Interactable).GetField("interactionPrompt", flags);
        if (promptField != null) promptField.SetValue(interactable, "[e] pick");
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
