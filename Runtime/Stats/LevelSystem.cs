using System;
using UnityEngine;
using UnityEngine.Events;

public class LevelSystem : MonoBehaviour
{
    public int Level { get; private set; } = 1;

    public int Experience { get; private set; }

    [SerializeField] private int maxLevel = 99;
    
    private int TotalExperienceRequiredForNextLevel => CalculateTotalExperienceForLevel(Level + 1);
    
    public int ExperienceRemainingForNextLevel => TotalExperienceRequiredForNextLevel -
                                                  Experience;
    
    private int ExperienceIntoCurrentLevel => Experience -
                                             CalculateTotalExperienceForLevel(Level);
    
    private int ExperienceRequiredForCurrentLevel => TotalExperienceRequiredForNextLevel -
                                                     CalculateTotalExperienceForLevel(Level);
    
    public float LevelProgress()
    {
        return (float) ExperienceIntoCurrentLevel / ExperienceRequiredForCurrentLevel;
    }
    
    public bool IsMaxLevel => Level >= maxLevel;
    
    [SerializeField]
    private UnityEvent<int, int> onLevelUp = new UnityEvent<int, int>();

    public event Action<int, int> OnLevelUpInternal;
    
    [SerializeField]
    private UnityEvent<int> onExperienceChange = new UnityEvent<int>();

    public event Action<int> OnExperienceChangeInternal;
    
    public void GainExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        
        Experience += amount;
        
        onExperienceChange?.Invoke(Experience);
        OnExperienceChangeInternal?.Invoke(Experience);
        
        while (Experience >= TotalExperienceRequiredForNextLevel &&
               !IsMaxLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Level++;

        onLevelUp?.Invoke(Level, ExperienceRequiredForCurrentLevel);
        OnLevelUpInternal?.Invoke(Level, ExperienceRequiredForCurrentLevel);
    }

    // Runescape-like XP formula
    private int CalculateTotalExperienceForLevel(int level)
    {
        return Mathf.FloorToInt((50 * Mathf.Pow(level, 2) - 50 * level) / 2);
    }

    // Oldschool Runescape-like XP formula, for fun
    private const float EulerMascheroni = 0.5772156649f; // y (Euler-Mascheroni constant)

    private int CalculateXPForLevelOSRS(int level)
    {
        if (level <= 1) return 0; // Level 1 requires no xp

        float powerFactor = Mathf.Pow(2, level / 7.0f);
        float xp = (1.0f / 8.0f) * (
            (level * level) - level + 600 * ((powerFactor - (21.0f / 7.0f)) / (Mathf.Pow(2, 1.0f / 7.0f) - 1.0f))
            - (level / 10.0f) - EulerMascheroni
            );

        return Mathf.FloorToInt(xp);
    }
}
