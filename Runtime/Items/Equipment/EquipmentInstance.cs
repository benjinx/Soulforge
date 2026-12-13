using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class EquipmentInstance : ItemInstance
{
    public EquipmentBase EquipmentBase => (EquipmentBase)itemBase;
    public List<StatModifier> statModifiers = new List<StatModifier>();

    public EquipmentInstance(EquipmentBase equipment) : base(equipment)
    {
        statModifiers = equipment.statModifiers.Select(m => m.CloneWithNewSource(this)).ToList();
    }

    public override bool CanStackWith(ItemInstance other)
    {
        return false;
    }
}
