using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField]
    private Image image;
    
    [SerializeField]
    private TextMeshProUGUI amountText;
    
    [SerializeField]
    private Button button;

    private Sprite cachedSprite;

    private Inventory inventory;
    private int index;

    public UnityEvent<int> onClicked;

    private void Awake()
    {
        cachedSprite = image.sprite;

        button.onClick.AddListener(HandleClick);
    }

    public void Initialize(Inventory inventory, int index)
    {
        this.inventory = inventory;
        this.index = index;

        Refresh();
    }

    public void Refresh()
    {
        InventorySlot slot = inventory.Slots[index];

        if (slot.IsEmpty)
        {
            image.sprite = cachedSprite;
            amountText.text = "";
            button.interactable = false;

            return;
        }

        image.sprite = slot.ItemBase.icon;

        amountText.text = slot.amount > 1
            ? slot.amount.ToString()
            : "";

        button.interactable = true;
    }

    private void HandleClick()
    {
        onClicked?.Invoke(index);
    }
}