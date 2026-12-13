using System;
using UnityEngine;

[Serializable]
public class DropEntry
{
    public ItemBase itemBase;
    
    public DropTable nestedTable;
    
    [Min(0.0f)]
    public float weight = 1.0f;

    public Vector2Int quantityRange = Vector2Int.one;

    public bool IsNestedTable => nestedTable != null;

    public bool IsValid
    {
        get
        {
            bool hasItem = itemBase != null;
            bool hasTable = nestedTable != null;

            // Exactly one reference must be assigned.
            return hasItem != hasTable && weight > 0f;
        }
    }
}
