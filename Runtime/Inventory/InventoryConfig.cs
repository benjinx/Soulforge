using UnityEngine;

[CreateAssetMenu(fileName = "InventoryConfig", menuName = "Scriptable Objects/Inventory/Inventory Config")]
public class InventoryConfig : ScriptableObject
{
    [Header("General")]
    [Min(1)]
    public int capacity = 28;

    [Header("Rules")]
    public bool allowStacking = true;
    
    public bool allowEquipment = true;

    public bool allowPartialAdd = true;
}
