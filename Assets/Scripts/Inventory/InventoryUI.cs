using UnityEngine;
using UnityEngine.UI;

// Put on the Canvas. Panel = the bar, Slot Icons = the slot Images.
// Hidden until the player has the bag; opens by itself when the bag is
// picked up. Tab hides / shows it. The chosen slot gets a yellow outline.
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private Text descriptionText;      // optional
    [SerializeField] private KeyCode toggleKey = KeyCode.Tab;
    [SerializeField] private Color emptyColor = new Color(0.15f, 0.15f, 0.15f, 0.8f);
    [SerializeField] private Color highlightColor = new Color(1f, 0.85f, 0.2f, 1f);

    private Outline[] outlines;
    private bool hadBag;

    void Start()
    {
        outlines = new Outline[slotIcons.Length];
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null) continue;
            var o = slotIcons[i].GetComponent<Outline>();
            if (o == null) o = slotIcons[i].gameObject.AddComponent<Outline>();
            o.effectColor = highlightColor;
            o.effectDistance = new Vector2(4f, -4f);
            outlines[i] = o;
        }

        if (Inventory.Instance != null) Inventory.Instance.OnChanged += Refresh;
        if (panel != null) panel.SetActive(false);
        Refresh();
    }

    void OnDestroy()
    {
        if (Inventory.Instance != null) Inventory.Instance.OnChanged -= Refresh;
    }

    void Update()
    {
        var inv = Inventory.Instance;
        if (panel != null && inv != null && inv.HasBag && Input.GetKeyDown(toggleKey))
            panel.SetActive(!panel.activeSelf);
    }

    void Refresh()
    {
        var inv = Inventory.Instance;
        bool hasBag = inv != null && inv.HasBag;

        // Open the bar automatically the moment the bag is picked up.
        if (hasBag && !hadBag && panel != null) panel.SetActive(true);
        if (!hasBag && panel != null) panel.SetActive(false);
        hadBag = hasBag;

        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null) continue;
            bool exists = inv != null && i < inv.MaxSlots;
            slotIcons[i].gameObject.SetActive(exists);
            if (!exists) continue;

            ItemData item = inv.GetSlot(i);
            slotIcons[i].enabled = true;
            slotIcons[i].sprite = item != null ? item.icon : null;
            slotIcons[i].color = item != null ? Color.white : emptyColor;
            if (outlines[i] != null) outlines[i].enabled = hasBag && i == inv.SelectedIndex;
        }

        if (descriptionText != null)
        {
            ItemData sel = hasBag ? inv.GetSlot(inv.SelectedIndex) : null;
            descriptionText.text = sel != null ? sel.displayName + "\n" + sel.description : "";
        }
    }
}
