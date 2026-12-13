using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CraftingBase", menuName = "Scriptable Objects/Items/CraftingBase")]
public class CraftingBase : ItemBase
{
    protected override void OnValidate()
    {
        base.OnValidate();

        itemType = ItemType.Crafting;
    }
}
