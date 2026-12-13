using UnityEngine;

public enum OreType
{
    Copper,
    Iron
}

public class OreVein : MonoBehaviour
{
    public OreType oreType;
    
    public ItemBase oreItem;
}
