
using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [Header("Inventory Settings")]
    [SerializeField] private int maxSlots = 2;
    [SerializeField] private bool hasBag = false;

    [Header("Controls")]
    [SerializeField] private KeyCode dropKey = KeyCode.G;

    [Header("Drop Settings")]
    [SerializeField] private string dropLayer = "Midground";
    [SerializeField] private float dropForwardOffset = 0.9f;
    [SerializeField] private float dropVerticalOffset = 0.15f;

    private ItemData[] slots;
    private GameObject[] slotObjects;
    private int selected;
    private Transform player;

    public bool HasBag => hasBag;
    public int MaxSlots => maxSlots;
    public int SelectedIndex => selected;

    public event Action OnChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        int count = Mathf.Max(1, maxSlots);
        slots = new ItemData[count];
        slotObjects = new GameObject[count];
    }

 private void Start()
{
    var interactor = FindFirstObjectByType<PlayerInteractor>();

    if (interactor != null)
    {
        player = interactor.transform;
        Debug.Log("Inventory found Player: " + player.name +
                  " at " + player.position);
    }
    else
    {
        Debug.LogError("Inventory could NOT find PlayerInteractor!");
    }
}
    private void Update()
    {
        if (!hasBag)
            return;

        for (int i = 0; i < slots.Length && i < 9; i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                Select(i);
        }

        float scroll = Input.mouseScrollDelta.y;

        if (scroll > 0f)
            Select((selected - 1 + slots.Length) % slots.Length);
        else if (scroll < 0f)
            Select((selected + 1) % slots.Length);

        if (Input.GetKeyDown(dropKey))
            DropSelected();
    }

    public ItemData GetSlot(int index)
    {
        if (slots == null || index < 0 || index >= slots.Length)
            return null;

        return slots[index];
    }

    public void UnlockBag()
    {
        if (hasBag)
            return;

        hasBag = true;

        Debug.Log("Got the bag! " + slots.Length + " slots unlocked.");

        OnChanged?.Invoke();
    }

    public void Select(int index)
    {
        if (index < 0 || index >= slots.Length || index == selected)
            return;

        selected = index;
        OnChanged?.Invoke();
    }

    public bool Add(ItemData item, GameObject worldObject = null)
    {
        if (!hasBag || item == null)
            return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
                continue;

            slots[i] = item;
            slotObjects[i] = worldObject;

            OnChanged?.Invoke();
            return true;
        }

        Debug.Log("Inventory is full.");
        return false;
    }

    public bool Has(string itemId)
    {
        foreach (var slot in slots)
        {
            if (slot != null && slot.itemId == itemId)
                return true;
        }

        return false;
    }

    public bool Remove(string itemId)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null || slots[i].itemId != itemId)
                continue;

            if (slotObjects[i] != null)
                Destroy(slotObjects[i]);

            slots[i] = null;
            slotObjects[i] = null;

            OnChanged?.Invoke();
            return true;
        }

        return false;
    }

    public void DropSelected()
    {
        if (slots == null || selected < 0 || selected >= slots.Length)
            return;

        ItemData item = slots[selected];

        if (item == null)
        {
            Debug.Log("Nothing in this slot.");
            return;
        }

        GameObject worldObject = slotObjects[selected];

        // Restore the original pickup object when available.
        if (worldObject != null)
        {
            DropExisting(worldObject);
        }
        else
        {
            SpawnDropped(item);
        }

        slots[selected] = null;
        slotObjects[selected] = null;

        OnChanged?.Invoke();

        Debug.Log("Dropped " + item.displayName);
    }

  private Vector3 GetDropPosition()
{
    if (player == null)
    {
        Debug.LogError("DROP ERROR: Player reference is NULL!");
        Debug.Log("Inventory position: " + transform.position);
        return transform.position;
    }

    Debug.Log("DROP DEBUG: Player = " + player.name);
    Debug.Log("Player position = " + player.position);
    Debug.Log("Inventory position = " + transform.position);

    float direction = player.localScale.x < 0f ? -1f : 1f;

    Vector3 dropPosition = player.position +
        new Vector3(
            direction * dropForwardOffset,
            dropVerticalOffset,
            0f
        );

    Debug.Log("Final drop position = " + dropPosition);

    return dropPosition;
}
    private void ConfigureDroppedObject(GameObject obj)
    {
        if (obj == null)
            return;

        obj.transform.SetParent(null, true);
        obj.transform.position = GetDropPosition();

        int layer = LayerMask.NameToLayer("Interactable");

        if (layer != -1)
            SetLayerRecursively(obj.transform, layer);

        var colliders = obj.GetComponentsInChildren<Collider2D>(true);

        if (colliders.Length == 0)
        {
            var newCollider = obj.AddComponent<BoxCollider2D>();
            newCollider.isTrigger = false;
            colliders = newCollider.GetComponents<Collider2D>();
        }

        foreach (var col in colliders)
            col.isTrigger = false;

        var rb = obj.GetComponent<Rigidbody2D>();

        if (rb == null)
            rb = obj.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;

        var playerRb = player != null
            ? player.GetComponent<Rigidbody2D>()
            : null;

        rb.gravityScale = playerRb != null
            ? playerRb.gravityScale
            : 1f;

        rb.freezeRotation = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (player != null)
        {
            var playerColliders =
                player.GetComponentsInChildren<Collider2D>();

            foreach (var itemCollider in colliders)
            {
                foreach (var playerCollider in playerColliders)
                {
                    if (playerCollider != null)
                        Physics2D.IgnoreCollision(
                            itemCollider,
                            playerCollider,
                            true
                        );
                }
            }
        }

        var sr = obj.GetComponent<SpriteRenderer>();

        if (sr != null && !string.IsNullOrEmpty(dropLayer))
            sr.sortingLayerName = dropLayer;

        var pickup = obj.GetComponent<ItemPickup>();

        if (pickup != null)
            pickup.ResetForDrop();

        obj.SetActive(true);
    }

    private void DropExisting(GameObject obj)
    {
        ConfigureDroppedObject(obj);
    }

    private void SpawnDropped(ItemData item)
    {
        GameObject obj = new GameObject("Dropped " + item.displayName);

        var sr = obj.AddComponent<SpriteRenderer>();

        sr.sprite = item.icon != null ? item.icon : DefaultSprite();
        sr.sortingOrder = 10;

        if (!string.IsNullOrEmpty(dropLayer))
            sr.sortingLayerName = dropLayer;

        obj.AddComponent<BoxCollider2D>();

        obj.AddComponent<Rigidbody2D>();

        var interactable = obj.AddComponent<Interactable>();
        var pickup = obj.AddComponent<ItemPickup>();

        pickup.SetupDropped(item);

        interactable.SetPrompt("[E] Pick up " + item.displayName);
        interactable.AddInteractListener(pickup.Pickup);

        ConfigureDroppedObject(obj);
    }

    private void SetLayerRecursively(Transform current, int layer)
    {
        current.gameObject.layer = layer;

        foreach (Transform child in current)
            SetLayerRecursively(child, layer);
    }

    private static Sprite defaultSprite;

    private static Sprite DefaultSprite()
    {
        if (defaultSprite != null)
            return defaultSprite;

        var texture = new Texture2D(16, 16);

        var pixels = new Color[16 * 16];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(1f, 0.85f, 0.3f, 1f);

        texture.SetPixels(pixels);
        texture.Apply();

        defaultSprite = Sprite.Create(
            texture,
            new Rect(0, 0, 16, 16),
            new Vector2(0.5f, 0.5f),
            32f
        );

        return defaultSprite;
    }
}
