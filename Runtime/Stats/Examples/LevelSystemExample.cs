using UnityEngine;

[RequireComponent(typeof(LevelSystem))]
public class LevelSystemExample : MonoBehaviour
{
    private LevelSystem levelSystem;
    
    private void Awake()
    {
        levelSystem = GetComponent<LevelSystem>();
    }

    private void OnEnable()
    {
        levelSystem.OnLevelUpInternal += LevelUp;

        levelSystem.OnExperienceChangeInternal += ExperienceGained;
    }

    private void Start()
    {
        levelSystem.GainExperience(500);
    }

    private void OnDisable()
    {
        levelSystem.OnExperienceChangeInternal -= ExperienceGained;
        levelSystem.OnLevelUpInternal -= LevelUp;
    }

    private void LevelUp(int level, int experienceUntilNextLevel)
    {
        Debug.Log("Leveled up to: " + level);
        Debug.Log("Experience until next level: " + experienceUntilNextLevel);
    }

    private void ExperienceGained(int experience)
    {
        Debug.Log("Experience gained: " + experience);
        Debug.Log("Experience: " + levelSystem.Experience);
    }
}
