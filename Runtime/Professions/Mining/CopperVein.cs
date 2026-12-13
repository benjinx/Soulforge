using UnityEngine;

public class CopperVein : OreVein, IInteractable, IInteractionPrompt
{
    [SerializeField]
    private string promptText = "Mine";

    [SerializeField]
    private Sprite promptIcon = null;
    
    public string PromptText => promptText;
    public Sprite PromptIcon => promptIcon;

    public float respawnInterval = 5.0f;

    private int durability = 3;
    
    private float respawnTimer = 0.0f;
    
    private SpriteRenderer spriteRenderer;

    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        oreType = OreType.Copper;
    }

    public void Update()
    {
        if (!CanInteract())
        {
            respawnTimer += Time.deltaTime;

            if (respawnTimer >= respawnInterval)
            {
                respawnTimer = 0;

                durability = 3;

                spriteRenderer.enabled = true;
                transform.localScale = Vector3.one;
            }
        }
    }
    
    public bool CanInteract()
    {
        if (durability > 0)
        {
            return true;
        }
        
        return false;
    }
    
    public void Interact(GameObject interactor)
    {
        SingletonManager.Get<Mining>().OnInteract(this);
        
        // Change node visibility
        transform.localScale *= 0.75f;
        
        Debug.LogError(oreType + " Mined");
        
        durability--;
        
        if (durability <= 0)
        {
            spriteRenderer.enabled = false;
        }
    }
}
