using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : InventoryContainer
{
    [SerializeField] private ItemDefinition[] startingItems;

    public void Start()
    {
        InitializeContainer();

        AddItems(startingItems);
    }

    public void ScrollItem(InputAction.CallbackContext context)
    {
        if(!context.performed) return;

        Vector2 scroll = context.ReadValue<Vector2>();

        if (scroll.y < 0f) NextSlot();
        else if(scroll.y > 0f) PreviousSlot();
    }
}
