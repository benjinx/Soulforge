using UnityEngine;

//[CreateAssetMenu(fileName = "ItemBase", menuName = "Scriptable Objects/ItemBase")]
public class ItemBase : ScriptableObject
{
    public enum ItemType
    {
        Equipment,
        Consumable,
        Crafting,
        Quest,
        Currency,
        Tool
    }

    public enum RarityType
    {
        Normal,
        Magic,
        Rare,
        Crafted,
        Unique,
        Mythic,
        Set,
    }

    protected virtual void OnValidate()
    {
        
    }
    
    [Header("General")]
    [ShowAssetPreview]
    //[ShowAssetPreview(128, 128)]
    public Sprite icon;
    
    public string itemName;
    
    [TextArea]
    public string itemDescription;
    
    [Header("Classification")]
    [Rarity]
    public RarityType rarityType;
    
    public ItemType itemType;

    [Header("Stacking")]
    [Min(1)]
    public virtual int MaxStackSize => 1;

    public virtual bool IsStackable => MaxStackSize > 1;
}
