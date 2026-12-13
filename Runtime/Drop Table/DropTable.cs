using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DropTable", menuName = "Scriptable Objects/Drop Table")]
public class DropTable : ScriptableObject
{
    [Range(0f, 1f)]
    public float overallDropChance = 1.0f;

    public List<DropEntry> entries = new List<DropEntry>();

    public DropResult GetRandomDrop()
    {
        // Overall chance check.
        if (Random.value > overallDropChance)
        {
            return null;
        }

        float totalWeight = GetTotalWeight();

        if (totalWeight <= 0f)
        {
            return null;
        }

        float roll = Random.Range(0f, totalWeight);

        foreach (DropEntry entry in entries)
        {
            if (!IsValidEntry(entry))
            {
                continue;
            }

            roll -= entry.weight;

            if (roll <= 0f)
            {
                return GetEntryResult(entry);
            }
        }

        return null;
    }

    private float GetTotalWeight()
    {
        float total = 0f;

        foreach (DropEntry entry in entries)
        {
            if (IsValidEntry(entry))
            {
                total += entry.weight;
            }
        }

        return total;
    }

    private bool IsValidEntry(DropEntry entry)
    {
        if (entry == null || entry.weight <= 0f)
        {
            return false;
        }

        // Exactly one source must be assigned.
        return (entry.itemBase != null) !=
               (entry.nestedTable != null);
    }

    private DropResult GetEntryResult(DropEntry entry)
    {
        // Roll nested table.
        if (entry.nestedTable != null)
        {
            return entry.nestedTable.GetRandomDrop();
        }

        // Roll quantity.
        int min = Mathf.Max(1, entry.quantityRange.x);
        int max = Mathf.Max(min, entry.quantityRange.y);

        int quantity = Random.Range(min, max + 1);

        return new DropResult(entry.itemBase, quantity);
    }
}