using System.Collections.Generic;
using UnityEngine;

public static class RarityColors
{
    private static readonly Dictionary<ItemBase.RarityType, Color> Colors = new()
    {
        { ItemBase.RarityType.Normal, new Color32(255, 255, 255, 255) }, // #FFFFFF, White
        { ItemBase.RarityType.Magic, new Color32(105, 105, 255, 255) }, // #6969FF, Blue
        { ItemBase.RarityType.Rare, new Color32(255, 255, 85, 255) }, // #FFFF55, Yellow
        { ItemBase.RarityType.Crafted, new Color32(255, 120, 40, 255) }, // #FF7828, Orange
        { ItemBase.RarityType.Unique, new Color32(255, 170, 0, 255) }, // #FFAA00, Amber
        { ItemBase.RarityType.Mythic, new Color32(228, 91, 219, 255) }, // #E45BDB, Magenta
        { ItemBase.RarityType.Set, new Color32(0, 204, 68, 255) }, // #00CC44, Green
    };

    public static Color GetColor(ItemBase.RarityType type)
    {
        return Colors.TryGetValue(type, out var color)
            ? color
            : Color.white;
    }
}
