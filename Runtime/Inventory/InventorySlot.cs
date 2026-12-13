using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    [SerializeReference]
    public ItemInstance itemInstance;

    public int amount;
    
    public bool IsEmpty => itemInstance == null;
    
    public ItemBase ItemBase => itemInstance?.itemBase;
    
    public bool IsStackable => itemInstance != null && itemInstance.CanStackWith(itemInstance);

    public void SetItem(ItemInstance itemInstance, int amount)
    {
        this.itemInstance = itemInstance;
        this.amount = amount;
    }

    public void Clear()
    {
        itemInstance = null;
        amount = 0;
    }
}
