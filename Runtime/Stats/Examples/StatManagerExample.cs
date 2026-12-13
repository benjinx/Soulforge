using UnityEngine;

public class StatManagerExample : MonoBehaviour
{
    private StatManager statManager;

    private void Start()
    {
        statManager = gameObject.AddComponent<StatManager>();

        // Set initial stat values
        statManager.stats[StatManager.StatType.Strength].SetBaseValue(10); // = new Stat(StatManager.StatType.Strength, 10);
        statManager.stats[StatManager.StatType.Dexterity].SetBaseValue(8); // = new Stat(StatManager.StatType.Dexterity, 8);
        statManager.stats[StatManager.StatType.Intellect].SetBaseValue(6); // = new Stat(StatManager.StatType.Intellect, 6);
        
        // Strength Conversions
        // Every 10 strength grants...
        // an additional 5 maximum life
        // 2% increased melee physical damage
        statManager.stats[StatManager.StatType.MaximumHealth].AddStatConversion(
            new StatConversion(
                    StatManager.StatType.Strength,
                    StatModifier.StatModifierType.Flat,
                    10,
                    5));
        
        statManager.stats[StatManager.StatType.PhysicalDamage].AddStatConversion(
            new StatConversion(
                StatManager.StatType.Strength, 
                StatModifier.StatModifierType.Increased,
                10,
                2));
        
        // Dexterity Conversions
        // Every 10 dexterity grants...
        // an additional 20 accuracy rating
        // 2% increased evasion rating
        statManager.stats[StatManager.StatType.Accuracy].AddStatConversion(
            new StatConversion(
                StatManager.StatType.Dexterity,
                StatModifier.StatModifierType.Flat,
                10,
                20));
        
        statManager.stats[StatManager.StatType.Evasion].AddStatConversion(
            new StatConversion(
                StatManager.StatType.Dexterity,
                StatModifier.StatModifierType.Increased,
                10,
                2));
        
        // Intelligence Conversions
        // Every 10 intelligence grants...
        // an additional 5 maximum mana
        // 1% increased maximum energy shield
        statManager.stats[StatManager.StatType.MaximumMana].AddStatConversion(
            new StatConversion(
                StatManager.StatType.Intellect,
                StatModifier.StatModifierType.Flat,
                10,
                5));
        
        statManager.stats[StatManager.StatType.MaximumEnergyShield].AddStatConversion(
            new StatConversion(
                StatManager.StatType.Intellect,
                StatModifier.StatModifierType.Increased,
                10,
                1));
        
        // Example of level up might automatically do this, or player chose to increase this via point distribution
        statManager.stats[StatManager.StatType.Strength].IncreasePermanent(2);

        // Equip an item that gives +5 strength
        statManager.AddStatModifier(
            "Sword of Strength",
            "Strength",
            StatManager.StatType.Strength,
            5,
            StatModifier.StatModifierType.Flat,
            this);

        // Apply a temporary +2 dexterity for 5 seconds
        statManager.AddStatModifier(
            "Cat-like Reflexes",
            "Dexterity for 5 seconds.",
            StatManager.StatType.Dexterity,
            2, 
            StatModifier.StatModifierType.Flat, 
            this,
            true, 
            5.0f);
        
        statManager.AddStatModifier(
            "Rainbow",
            "Rainbow",
            StatManager.StatType.AllPrimaryStats,
            500,
            StatModifier.StatModifierType.Flat,
            this);

        // Get current strength value
        float strengthValue = statManager.stats[StatManager.StatType.Strength].GetValue();
        Debug.Log("Strength Value: " + strengthValue);

        float dexterityValue = statManager.stats[StatManager.StatType.Dexterity].GetValue();
        Debug.Log("Dexterity Value: " + dexterityValue);

        Debug.Log("Please wait 5 seconds for duration...");
        Invoke(nameof(DelayedDexLog), 5.0f);
        
        float maximumHealthValue = statManager.stats[StatManager.StatType.MaximumHealth].GetValue();
        Debug.Log("Maximum Health Value: " + maximumHealthValue);
        
        float physicalDamageValue = statManager.stats[StatManager.StatType.PhysicalDamage].GetValue();
        Debug.Log("Physical Damage Value: " + physicalDamageValue);
        
        float accuracyValue = statManager.stats[StatManager.StatType.Accuracy].GetValue();
        Debug.Log("Accuracy Value: " + accuracyValue);
        
        float evasionValue = statManager.stats[StatManager.StatType.Evasion].GetValue();
        Debug.Log("Evasion Value: " + evasionValue);
        
        float maximumManaValue = statManager.stats[StatManager.StatType.MaximumMana].GetValue();
        Debug.Log("Maximum Mana Value: " + maximumManaValue);
        
        float maximumEnergyShieldValue = statManager.stats[StatManager.StatType.MaximumEnergyShield].GetValue();
        Debug.Log("Maximum Energy Shield Value: " + maximumEnergyShieldValue);
    }

    private void DelayedDexLog()
    {
        float dexterityValue = statManager.stats[StatManager.StatType.Dexterity].GetValue();
        Debug.Log("Dexterity Value: " + dexterityValue);
    }
}
