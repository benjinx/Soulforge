using System;
using UnityEngine;

public class EquipmentInventoryBridge : MonoBehaviour
{
    [SerializeField]
    private EquipmentManager equipmentManager;
    
    [SerializeField]
    private Inventory inventory;

    private void OnEnable()
    {
        equipmentManager.OnUnequipped.AddListener(ReturnToInventory);
    }

    private void OnDisable()
    {
        equipmentManager.OnUnequipped.RemoveListener(ReturnToInventory);
    }

    private void ReturnToInventory(EquipmentInstance equipmentInstance)
    {
        int amountAdded = inventory.AddItem(equipmentInstance);

        if (amountAdded == 0)
        {
            Debug.LogError("Couldn't return item to inventory: " + equipmentInstance.EquipmentBase.itemName);
        }
    }
}
