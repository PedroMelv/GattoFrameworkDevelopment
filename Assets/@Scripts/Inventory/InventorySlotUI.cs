using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    public int slotIndex;

    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI stackSizeText;
    public void UpdateSlotUI(InventorySlotUpdateContext ISUC)
    {
        if (ISUC.slotIndex != slotIndex) return;

        ItemInstance itemInstance = ISUC.GetItem();

        if (itemInstance == null || itemInstance.IsEmpty)
        {
            UpdateIcon(null);
            UpdateItemNameText("");
            UpdateStackSizeText(0);
        }
        else
        {
            UpdateIcon(itemInstance.itemDefinition.itemIcon);
            UpdateItemNameText(itemInstance.itemDefinition.itemName);
            UpdateStackSizeText(itemInstance.currentStack);
        }
    }


    private void UpdateIcon(Sprite icon)
    {
        if (itemIcon == null) return;

        itemIcon.sprite = icon;
        itemIcon.enabled = icon != null;
    }
    private void UpdateStackSizeText(int stackSize)
    {
        if(stackSizeText == null) return;

        stackSizeText.text = stackSize > 1 ? stackSize.ToString() : string.Empty;
    }
    private void UpdateItemNameText(string itemName)
    {
        if(itemNameText == null) return;

        itemNameText.text = itemName;
    }
}

public class InventorySlotUpdateContext
{
    public InventoryContainer container;
    public int slotIndex;

    public ItemInstance GetItem()
    {
        return container.GetItem(slotIndex);
    }
}