using UnityEngine;

// One asset per item. Create via: right-click > Create > Terminal > Item
[CreateAssetMenu(menuName = "Terminal/Item", fileName = "NewItem")]
public class ItemData : ScriptableObject
{
    public string itemId;                 // unique, e.g. "cabin_key"
    public string displayName;            // e.g. "Rusty Key"
    [TextArea] public string description; // clue / flavour text
    public Sprite icon;
}
