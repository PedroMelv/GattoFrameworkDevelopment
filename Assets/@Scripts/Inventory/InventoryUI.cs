using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventoryContainer inventoryContainer;

    [SerializeField] private RectTransform selectedSlotOverlayTransform;

    [SerializeField] private InventorySlotUI[] inventorySlots;
    private void Awake()
    {
        if (inventoryContainer != null)
        {
            inventoryContainer.OnInventoryChanged += OnInventoryChanged;
        }
    }
    private void OnDestroy()
    {
        if (inventoryContainer != null)
        {
            inventoryContainer.OnInventoryChanged -= OnInventoryChanged;
        }
    }
    private void OnInventoryChanged(InventoryContainer container)
    {
        SetSelectedSlot(container.SelectedSlotIndex);

        InventorySlotUpdateContext context = new InventorySlotUpdateContext
        {
            container = container,
            slotIndex = -1
        };

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            context.slotIndex = i;
            inventorySlots[i].UpdateSlotUI(context);
        }
    }

    private void SetSelectedSlot(int selected)
    {
        if (selectedSlotOverlayTransform == null) return;

        if(selected == -1)
        {
            selectedSlotOverlayTransform.gameObject.SetActive(false);
            return;
        }

        selectedSlotOverlayTransform.gameObject.SetActive(true);

        InventorySlotUI slotUI = inventorySlots[selected];

        selectedSlotOverlayTransform.position = (slotUI.transform as RectTransform).position;
    }
}
