using UnityEngine;

public class DropResult
{
    public ItemBase itemBase;
    public int quantity;

    public DropResult(ItemBase itemBase, int quantity)
    {
        this.itemBase = itemBase;
        this.quantity = quantity;
    }
}
