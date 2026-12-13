using System;

[Serializable]
public class ItemInstance
{
    public ItemBase itemBase;

    public string instanceID;

    public ItemInstance(ItemBase itemBase)
    {
        this.itemBase = itemBase;
        
        instanceID = Guid.NewGuid().ToString();
    }

    public virtual bool CanStackWith(ItemInstance other)
    {
        return other != null &&
               itemBase != null &&
               itemBase.IsStackable &&
               itemBase == other.itemBase;
    }
}
