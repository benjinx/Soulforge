using UnityEngine;

[CreateAssetMenu(fileName = "ArmorBase", menuName = "Scriptable Objects/Equipment/Armor Base", order = 0)]
public class ArmorBase : EquipmentBase
{
    public enum ArmorType
    {
        Helmet,
        Cape,
        Shoulder,
        Chest,
        Legs,
        Belt,
        Gloves,
        Boots
    }
    
    public ArmorType armorType;

    protected override void OnValidate()
    {
        base.OnValidate();

        equipmentType = EquipmentType.Armor;
    }
}
