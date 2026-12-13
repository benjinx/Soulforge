using System.Collections.Generic;
using UnityEngine;

public class ItemTest : MonoBehaviour
{
    private EquipmentManager equipmentManager;

    private Inventory inventory;

    public List<EquipmentBase> equipment = new List<EquipmentBase>();
    
    void Awake()
    {
        equipmentManager = GetComponent<EquipmentManager>();
        inventory = GetComponent<Inventory>();
    }

    private void Start()
    {
        // Add equipment to inventory at start
        foreach (EquipmentBase equip in equipment)
        {
            inventory.AddItem(new EquipmentInstance(equip));
        }
    }
}
