using UnityEngine;

public class InventoryInteraction : MonoBehaviour
{
    [SerializeField]
    private Inventory inventory;
    
    [SerializeField]
    private InventoryUI inventoryUI;
    
    [SerializeField]
    private EquipmentManager equipmentManager;
    
    // [SerializeField]
    // private ItemUseSystem itemUseSystem;

    private void OnEnable()
    {
        inventoryUI.slotClicked.AddListener(HandleSlotClicked);
    }

    private void HandleSlotClicked(int index)
    {
        if (index < 0 || index >= inventory.Slots.Count)
        {
            return;
        }
        
        InventorySlot slot = inventory.Slots[index];

        if (slot.IsEmpty)
        {
            return;
        }

        ItemInstance itemInstance = slot.itemInstance;
        
        // Equipment
        if (itemInstance is EquipmentInstance equipmentInstance)
        {
            TryEquip(equipmentInstance);
            return;
        }
        
        // Consumables
        if (itemInstance.itemBase.itemType == ItemBase.ItemType.Consumable)
        {
            TryUse(itemInstance);
        }
    }

    private void TryEquip(EquipmentInstance equipmentInstance)
    {
        // Remove the incoming item from the inventory first.
        if (!inventory.RemoveInstance(equipmentInstance))
        {
            return;
        }

        // Attempt to equip it.
        if (!equipmentManager.TryEquip(equipmentInstance))
        {
            // If we fail to equip, return to inventory
            inventory.AddItem(equipmentInstance);
        }
    }

    private void TryUse(ItemInstance itemInstance)
    {
        // if (itemUseSystem.TryUse(itemInstance))
        // {
        //     inventory.RemoveInstance(itemInstance);
        // }
    }
}
