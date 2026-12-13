using System.Collections.Generic;
using UnityEngine;

public class EquipmentBase : ItemBase
{
    public enum EquipmentType
    {
        Weapon,
        OffHand,
        Armor,
        Jewelry,
    }
    
    protected override void OnValidate()
    {
        base.OnValidate();
        
        itemType = ItemType.Equipment;
        
        classRequirement = EquipmentManager.CharacterClass.Warrior |
                           EquipmentManager.CharacterClass.Magician |
                           EquipmentManager.CharacterClass.Bowmen |
                           EquipmentManager.CharacterClass.Thieves |
                           EquipmentManager.CharacterClass.Pirate;
    }
    
    [Header("Equipment")]
    public EquipmentType equipmentType;
    
    [Header("Requirements")]
    public EquipmentManager.CharacterClass classRequirement;
    
    public int levelRequirement;
    
    public int strengthRequirement;

    public int dexterityRequirement;

    public int intelligenceRequirement;

    [Header("Stats")]
    public List<StatModifier> statModifiers;
    
    // Some special items may be able to change or add these
    //public List<StatConversion> statConversions;
}
