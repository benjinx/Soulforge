using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Mining : Profession
{
    public float miningInterval = 2.5f;
    public int successChance = 60;

    private Inventory inventory;
    
    private LevelSystem levelSystem;
    
    private bool isMining = false;

    private IInteractable interactable;

    private float miningTimer;
    
    public List<OreExpTuple> oreExpTable = new List<OreExpTuple>();

    [Serializable]
    public struct OreExpTuple
    {
        public OreType oreType;
        public int amount;
    }
    
    public void Awake()
    {
        if (!SingletonManager.CreateSingleton(this))
        {
            return;
        }

        inventory = GetComponent<Inventory>();
    }
    
    public void Start()
    {
        professionType = ProfessionType.Gathering;

        miningTimer = miningInterval;

        levelSystem = gameObject.AddComponent<LevelSystem>();
    }

    public void Update()
    {
        if (!isMining)
            return;
        
        Debug.LogError("Swinging Pickaxe");

        miningTimer -= Time.deltaTime;
        
        float progress = /*1.0f - */(miningTimer / miningInterval);
        SingletonManager.Get<ProgressBar>().onProgressChanged?.Invoke(progress);

        if (miningTimer > 0.0f)
            return;
        
        miningTimer = miningInterval;
        
        Debug.LogError("Check for ore");
        
        // Check for success - each attempt has a chance to yield
        if (Random.Range(0, 100) < successChance) // default 60%
        {
            if (inventory.AddItem(((OreVein)interactable).oreItem) == 0)
            {
                Debug.Log("Something happened...");
                StopMining();
                return;
            }
            
            interactable.Interact(gameObject);
            
            levelSystem.GainExperience(GetExperience(((OreVein)interactable).oreType));

            if (!interactable.CanInteract())
            {
                StopMining();
            }
        }
    }

    public int GetExperience(OreType oreType)
    {
        foreach (OreExpTuple oreExp in oreExpTable)
        {
            if (oreExp.oreType == oreType)
            {
                return oreExp.amount;
            }
        }

        return 0;
    }

    public override void OnInteract(IInteractable interactable)
    {
        isMining = true;
        
        this.interactable = interactable;
        
        miningTimer = miningInterval;
        
        SingletonManager.Get<ProgressBar>().onProgressChanged?.Invoke(0.0f);
    }

    public void StopMining()
    {
        isMining = false;
                
        interactable = null;
        
        SingletonManager.Get<ProgressBar>().onProgressChanged?.Invoke(0.0f);
    }
}
