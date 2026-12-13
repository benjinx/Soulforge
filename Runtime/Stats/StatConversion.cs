using System;

[Serializable]
public class StatConversion
{
    public StatManager.StatType sourceStat;

    public StatModifier.StatModifierType statModifierType;

    public int sourceAmountRequired;
    
    public float conversionRate;

    public StatConversion(StatManager.StatType sourceStat,
        StatModifier.StatModifierType statModifierType,
        int sourceAmountRequired,
        float conversionRate)
    {
        this.sourceStat = sourceStat;
        this.statModifierType = statModifierType;
        this.sourceAmountRequired = sourceAmountRequired;
        this.conversionRate = conversionRate;
    }
}
