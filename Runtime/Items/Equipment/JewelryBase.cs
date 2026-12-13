using UnityEngine;

[CreateAssetMenu(fileName = "JewelryBase", menuName = "Scriptable Objects/Equipment/Jewelry Base",  order = 1)]
public class JewelryBase : EquipmentBase
{
    public enum JewelryType
    {
        Ring,
        Amulet,
        Earring
    }
    
    public JewelryType jewelryType;

    protected override void OnValidate()
    {
        base.OnValidate();

        equipmentType = EquipmentType.Jewelry;
    }
}
