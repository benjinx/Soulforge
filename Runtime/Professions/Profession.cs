using UnityEngine;

public class Profession : MonoBehaviour
{
    // Types:
    // Mining - Break ore deposits throughout the world. Leveling improves gathering speed and success, unlocks rarer veins, and eventually lets you extract special minerals from places you couldn't exploit before.
    // Blacksmithing - Process ores into bars and turn bars into useful products. Your level unlocks more complex recipes, equipment, gathering tools, and specialized components.
    // Woodcutting - Harvest trees in different regions. Better axes and levels unlock harder trees, new wood types, and rare drops used in crafting or construction.
    // Fletching - Bows/ammo/crossbow
    // Foraging - Collect herbs, mushrooms, flowers, and magical plants. Rare plants appear in specific biomes, at certain elevations, or under special conditions.
    // Alchemy - Potions, elixirs, antidotes, buffs, utility consumes.
    // Skinning - Harvest hides, pelts, scales.
    // Leatherworking - Hides into leather armor
    // Fishing - Fish in ponds, rivers, coastlines, and hidden locations. Leveling improves catches and opens access to new species, fishing equipment, cooking ingredients, and unusual treasures.
    // Cooking - yes chef, food good buffs.
    // Tailoring - Cloth and fibers into armor/bags/robes
    // Enchanting - Enchant, and make magic weapons
    // Jewelcrafting - Accessories/gems
    // Engineering - Gadgets, explosives, and utility
    
    // Consider:
    // Inscription
    // Archaeoloy
    // Weaponcrafting, instead of blacksmithing? mmmm
    // Arcforging, crafting for staffs/magic..? Spellcrafting, Artificing
    // Farming
    // Hunter
    // Slayer
    // Construction
    
    public enum ProfessionType
    {
        Gathering,
        Artisan
    }
    
    public ProfessionType professionType;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void OnInteract(IInteractable interactable)
    {
        
    }
}
