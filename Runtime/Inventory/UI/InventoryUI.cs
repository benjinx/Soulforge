using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class InventoryUI : MonoBehaviour
{
    [SerializeField]
    private Inventory inventory;

    [SerializeField]
    private InventorySlotUI slotPrefab;

    [SerializeField]
    private Transform gridContainer;

    private readonly List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();

    public UnityEvent<int> slotClicked;
    
    private void Start()
    {
        CreateSlots();

        inventory.onSlotChanged.AddListener(RefreshSlot);
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.onSlotChanged.RemoveListener(RefreshSlot);
        }
    }

    private void CreateSlots()
    {
        for (int i = 0; i < inventory.Slots.Count; i++)
        {
            InventorySlotUI slotUI = Instantiate(
                slotPrefab,
                gridContainer
            );

            slotUI.Initialize(inventory, i);
            slotUI.onClicked.AddListener(HandleSlotClicked);

            slotUIs.Add(slotUI);
        }
    }

    private void RefreshSlot(int index)
    {
        if (index < 0 ||
            index >= slotUIs.Count)
        {
            return;
        }

        slotUIs[index].Refresh();
    }

    private void HandleSlotClicked(int index)
    {
        slotClicked?.Invoke(index);
    }
}