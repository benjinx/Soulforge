using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public class StatManager : MonoBehaviour
{
    public enum StatType
    {
        // Primary Stat
        Strength, // Increase melee damage, or stamina
        Dexterity, // Improve critical hit chance, dodge rate, accuracy
        Intellect, // Increase mana pool, spell damage, magic defense
        AllPrimaryStats,
        
        ColdResistance,
        FireResistance,
        LightningResistance,
        ChaosResistance,
        AllElementalResistance,
        
        MaximumHealth,
        MaximumMana,
        LifeRegeneration,
        ManaRegeneration,
        LifeLeech,
        ManaLeech,
        
        Armor,
        Evasion,
        MaximumEnergyShield,
        BlockChance,
        
        Penetration,
        Accuracy,
        AttackPower,
        SpellPower,
        CriticalChance,
        CriticalDamage,
        
        PhysicalDamage,
        ColdDamage,
        FireDamage,
        LightningDamage,
        ChaosDamage,
        
        AttackSpeed,
        CastSpeed,
        
        MovementSpeed,
        
        CooldownReduction,
    }
    
    // Area of Effect
    // Projectile Count
    // Damage over time
    // Ailment Chance
    // Damage converted to another type
    // Additional projectiles
    // Abilities gain additional targets
    // Critical hits apply status effects
    // Gain resources when killing an enemy
    // Damage scales with attributes
    // Attacks trigger other abilities
    // Increased damage under specific conditions
    // Abilities gain additional effects
    // Summoned creatures inherit player stats
    
    public SerializedDictionary<StatType, Stat> stats = new SerializedDictionary<StatType, Stat>();
    
    public void Awake()
    {
        foreach (StatType statType in Enum.GetValues(typeof(StatType)))
        {
            if (statType == StatType.AllPrimaryStats ||
                statType == StatType.AllElementalResistance)
            {
                continue;
            }
            
            stats[statType] = new Stat(this, statType);
        }
    }

    private void Update()
    {
        UpdateTemporaryModifiers(Time.deltaTime);
    }

    public void AddStatModifier(
        string modifierName,
        string description,
        StatType statType,
        float value,
        StatModifier.StatModifierType statModifierType,
        object source,
        bool temporary = false,
        float duration = 0.0f)
    {
        if (statType == StatType.AllPrimaryStats)
        {
            stats[StatType.Strength].AddModifier(new StatModifier(
                modifierName,
                description,
                StatType.Strength,
                value,
                statModifierType,
                source,
                temporary,
                duration));
            
            stats[StatType.Dexterity].AddModifier(new StatModifier(
                modifierName,
                description,
                StatType.Dexterity,
                value,
                statModifierType,
                source,
                temporary,
                duration));
            
            stats[StatType.Intellect].AddModifier(new StatModifier(
                modifierName,
                description,
                StatType.Intellect,
                value,
                statModifierType,
                source,
                temporary,
                duration));

            return;
        }
        
        if (!stats.ContainsKey(statType))
        {
            return;
        }
        
        StatModifier statModifier = new StatModifier(
            modifierName,
            description,
            statType,
            value,
            statModifierType,
            source,
            temporary,
            duration);
        
        stats[statType].AddModifier(statModifier);
    }

    public void AddStatModifier(StatModifier statModifier)
    {
        if (!stats.ContainsKey(statModifier.statType))
        {
            return;
        }
        
        stats[statModifier.statType].AddModifier(statModifier);
    }

    private void UpdateTemporaryModifiers(float deltaTime)
    {
        foreach (Stat stat in stats.Values)
        {
            List<StatModifier> expiredModifiers = new List<StatModifier>();

            foreach (StatModifier statModifier in stat.GetModifiers())
            {
                if (statModifier.isTemporary)
                {
                    statModifier.ReduceDuration(deltaTime);

                    if (statModifier.duration <= 0.0f)
                    {
                        expiredModifiers.Add(statModifier);
                        
                        statModifier.onExpire?.Invoke();
                    }
                }
            }

            foreach (StatModifier statModifier in expiredModifiers)
            {
                stat.RemoveModifier(statModifier);
            }
        }
    }
}
