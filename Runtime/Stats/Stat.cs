using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

[Serializable]
public class Stat
{
    private StatManager statManager;
    
    [SerializeField, ReadOnly]
    private StatManager.StatType type;
    
    [SerializeField, ReadOnly]
    private float debugTotalValue = 0;
    
    // The original base value, we should never change this from the original
    // Starting Stat value, if a secondary, it will be calculated instead of set
    private float baseValue;

    // Permanent value such as talent tree or attributes from a level-up
    // Level ups, talents, permanent effects
    private float permanentValue;

    [SerializeField]
    private List<StatConversion> statConversions = new List<StatConversion>();
    
    [SerializeField]
    private List<StatModifier> modifiers = new List<StatModifier>();
    
    public UnityEvent<Stat> onStatChange = new UnityEvent<Stat>();
    
    public Stat(StatManager statManager, StatManager.StatType type)
    {
        this.statManager = statManager;
        this.type = type;
        this.baseValue = 0;
    }
    
    public Stat(StatManager statManager, StatManager.StatType type, float baseValue)
    {
        this.statManager = statManager;
        this.type = type;
        this.baseValue = baseValue;
        
        onStatChange?.Invoke(this);
    }

    public void SetBaseValue(float value)
    {
        this.baseValue = value;
    }

    public void IncreasePermanent(float value)
    {
        permanentValue += value;
        
        onStatChange?.Invoke(this);
    }

    public void DecreasePermanent(float value)
    {
        permanentValue -= value;
        
        onStatChange?.Invoke(this);
    }
    
    public void IncreaseByPercentage(int value)
    {
        // permanentValue *= (1 + percent / 100.0f);
        permanentValue += permanentValue * (value / 100.0f);
        
        onStatChange?.Invoke(this);
    }
    
    public void DecreaseByPercentage(int value)
    {
        // permanentValue *= (1 - percent / 100.0f);
        permanentValue -= permanentValue * (value / 100.0f);
        
        onStatChange?.Invoke(this);
    }
    
    public void AddModifier(StatModifier modifier)
    {
        modifiers.Add(modifier);
        
        onStatChange?.Invoke(this);
    }

    public void AddModifiers(List<StatModifier> modifiers)
    {
        this.modifiers.AddRange(modifiers);
    }

    public void RemoveModifier(StatModifier modifier)
    {
        modifiers.Remove(modifier);
        
        onStatChange?.Invoke(this);
    }

    public void RemoveAllModifiersFromSource(object source)
    {
        modifiers.RemoveAll(modifier => modifier.Source == source);
        
        onStatChange?.Invoke(this);
    }

    public List<StatModifier> GetModifiers()
    {
        return modifiers;
    }

    public void AddStatConversion(StatConversion statConversion)
    {
        statConversions.Add(statConversion);
    }

    public void RemoveStatConversion(StatConversion statConversion)
    {
        statConversions.Remove(statConversion);
    }

    public float GetValue()
    {
        float flat = 0.0f;
        float increased = 0.0f;
        float more = 1.0f;
        float reduced = 0.0f;
        float less = 1.0f;
        
        foreach (StatModifier modifier in modifiers)
        {
            switch (modifier.statModifierType)
            {
                case StatModifier.StatModifierType.Flat:
                    flat += modifier.value;
                    break;
                case StatModifier.StatModifierType.Increased:
                    increased += modifier.value;
                    break;
                case StatModifier.StatModifierType.More:
                    more *= 1 + modifier.value / 100.0f;
                    break;
                case StatModifier.StatModifierType.Reduced:
                    reduced += modifier.value;
                    break;
                case StatModifier.StatModifierType.Less:
                    less *= 1 - modifier.value / 100.0f;
                    break;
            }
        }

        foreach (StatConversion statConversion in statConversions)
        {
            if (statConversion.sourceStat == type ||
                statConversion.sourceAmountRequired <= 0)
            {
                continue;
            }

            float sourceValue = statManager.stats[statConversion.sourceStat].GetValue();

            float conversionCount = Mathf.Floor(sourceValue /
                                                statConversion.sourceAmountRequired);

            float conversionValue = conversionCount * statConversion.conversionRate;

            switch (statConversion.statModifierType)
            {
                case StatModifier.StatModifierType.Flat:
                    flat += conversionValue;
                    break;
                case StatModifier.StatModifierType.Increased:
                    increased += conversionValue;
                    break;
                case StatModifier.StatModifierType.More:
                    more *= 1 + conversionValue / 100.0f;
                    break;
                case StatModifier.StatModifierType.Reduced:
                    reduced += conversionValue;
                    break;
                case StatModifier.StatModifierType.Less:
                    less *= 1 - conversionValue / 100.0f;
                    break;
            }
        }

        return debugTotalValue = (baseValue + permanentValue + flat) * (1.0f + (increased - reduced) / 100.0f) * more * less;
    }
}
