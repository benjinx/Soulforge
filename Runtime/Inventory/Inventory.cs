using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    [SerializeField]
    private InventoryConfig inventoryConfig;
    
    [SerializeField]
    private List<InventorySlot> slots = new List<InventorySlot>();
    
    public IReadOnlyList<InventorySlot> Slots => slots;

    public int Capacity => slots.Count;

    public UnityEvent<int> onSlotChanged;
    public UnityEvent onInventoryChanged;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (inventoryConfig == null)
        {
            Debug.LogError("Inventory requires an InventoryConfig", this);
            return;
        }
        
        slots.Clear();

        for (int i = 0; i < inventoryConfig.capacity; i++)
        {
            slots.Add(new InventorySlot());
        }
    }

    public int AddItem(ItemBase item, int amount = 1)
    {
        if (item == null ||
            amount <= 0)
        {
            return 0;
        }

        if (item is EquipmentBase && !inventoryConfig.allowEquipment)
        {
            return 0;
        }

        ItemInstance itemInstance = CreateItemInstance(item);

        return AddItem(itemInstance, amount);
    }

    public int AddItem(ItemInstance itemInstance, int amount = 1)
    {
        if (itemInstance == null ||
            itemInstance.itemBase == null ||
            amount <= 0)
        {
            return 0;
        }
        
        ItemBase itemBase = itemInstance.itemBase;

        if (itemInstance is EquipmentInstance && !inventoryConfig.allowEquipment)
        {
            return 0;
        }

        int maxStack = inventoryConfig.allowStacking ? Mathf.Max(1, itemBase.MaxStackSize) : 1;
        
        int available = GetAvailableSpace(itemInstance, maxStack);

        if (available < amount && !inventoryConfig.allowPartialAdd)
        {
            return 0;
        }
        
        int remaining = Mathf.Min(amount, available);
        int added = remaining;
        
        // Fill existing stacks first
        if (maxStack > 1)
        {
            for (int i = 0; i < slots.Count && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];

                if (slot.IsEmpty)
                {
                    continue;
                }

                if (!slot.itemInstance.CanStackWith(itemInstance))
                {
                    continue;
                }
                
                int space = maxStack - slot.amount;

                if (space <= 0)
                {
                    continue;
                }
                
                int stackAmount = Mathf.Min(space, remaining);
                
                slot.amount += stackAmount;
                remaining -= stackAmount;

                NotifySlotChanged(i);
            }
        }
        
        // Create new stacks in empty slots
        for (int i = 0; i < slots.Count && remaining > 0; i++)
        {
            InventorySlot slot = slots[i];

            if (!slot.IsEmpty)
            {
                continue;
            }

            int stackAmount = Mathf.Min(maxStack, remaining);
            
            slot.SetItem(itemInstance, stackAmount);
            
            remaining -= stackAmount;

            NotifySlotChanged(i);
        }

        return added;
    }

    public bool RemoveItem(ItemBase item, int amount = 1)
    {
        if (item == null ||
            amount <= 0)
        {
            return false;
        }

        if (GetAmount(item) < amount)
        {
            return false;
        }
        
        int remaining = amount;

        for (int i = 0; i < slots.Count && remaining > 0; i++)
        {
            InventorySlot slot = slots[i];

            if (slot.ItemBase != item ||
                slot.itemInstance is EquipmentInstance)
            {
                continue;
            }
            
            int removed = Mathf.Min(slot.amount, remaining);
            
            slot.amount -= removed;
            remaining -= removed;

            if (slot.amount <= 0)
            {
                slot.Clear();
            }

            NotifySlotChanged(i);
        }
        
        return true;
    }

    public bool RemoveInstance(ItemInstance itemInstance)
    {
        if (itemInstance == null)
        {
            return false;
        }

        for (int i = 0; i < slots.Count; i++)
        {
            InventorySlot slot = slots[i];

            if (slot.IsEmpty)
            {
                continue;
            }

            if (slot.itemInstance != itemInstance)
            {
                continue;
            }
            
            slot.Clear();

            NotifySlotChanged(i);

            return true;
        }

        return false;
    }

    public int GetAmount(ItemBase itemBase)
    {
        if (itemBase == null)
        {
            return 0;
        }

        int amount = 0;

        foreach (InventorySlot inventorySlot in slots)
        {
            if (inventorySlot.ItemBase == itemBase)
            {
                amount += inventorySlot.amount;
            }
        }
        
        return amount;
    }

    public bool Contains(ItemBase itemBase, int amount = 1)
    {
        return GetAmount(itemBase) >= amount;
    }

    public bool HasSpaceFor(ItemInstance itemInstance, int amount = 1)
    {
        if (itemInstance == null ||
            itemInstance.itemBase == null ||
            amount <= 0)
        {
            return false;
        }
        
        int maxStack = inventoryConfig.allowStacking ? Mathf.Max(1, itemInstance.itemBase.MaxStackSize) : 1;

        return GetAvailableSpace(itemInstance, maxStack) >= amount;
    }

    public void Clear()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].IsEmpty)
            {
                continue;
            }
            
            slots[i].Clear();

            NotifySlotChanged(i);
        }
    }

    private int GetAvailableSpace(ItemInstance itemInstance, int maxStack)
    {
        int available = 0;

        if (maxStack > 1)
        {
            foreach (InventorySlot inventorySlot in slots)
            {
                if (!inventorySlot.IsEmpty &&
                    inventorySlot.itemInstance.CanStackWith(itemInstance))
                {
                    available += Mathf.Max(0, maxStack - inventorySlot.amount);
                }
            }
        }

        foreach (InventorySlot inventorySlot in slots)
        {
            if (inventorySlot.IsEmpty)
            {
                available += maxStack;
            }
        }

        return available;
    }

    private ItemInstance CreateItemInstance(ItemBase itemBase)
    {
        if (itemBase is EquipmentBase equipmentBase)
        {
            return new EquipmentInstance(equipmentBase);
        }
        
        return new ItemInstance(itemBase);
    }

    private void NotifySlotChanged(int index)
    {
        onSlotChanged?.Invoke(index);
        onInventoryChanged?.Invoke();
    }
}
