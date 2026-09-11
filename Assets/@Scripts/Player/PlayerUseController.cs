using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerUseController : MonoBehaviour
{
    private InventoryContainer inventoryContainer;
    private Interactor interactor;

    [SerializeField] private UseAction fallbackAction;

    private void Awake()
    {
        interactor = GetComponent<Interactor>();
        inventoryContainer = GetComponent<InventoryContainer>();
    }


    public void UseItemInput(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
            UseItem();
    }

    private void UseItem()
    {
        if (inventoryContainer == null || interactor == null) return;

        ItemInstance currentItem = inventoryContainer.GetSelectedItem();
        if (currentItem == null)
        {
            UseFallbackAction();
            return;
        }

        int tryUse = 0;

        do
        {
            UseAction useAction = currentItem.GetUseAction(tryUse);
            if (useAction == null)
            {
                UseFallbackAction();
                break;
            }

            if(TriggerUseAction(useAction, currentItem))
            {
                break;
            }

            tryUse++;
        }
        while (true);
    }

    private void UseFallbackAction()
    {
        if (fallbackAction == null) return;
        TriggerUseAction(fallbackAction);
    }
    private bool TriggerUseAction(UseAction useAction, ItemInstance currentItem = null)
    {
        UseActionContext useCtx = new UseActionContext(interactor, inventoryContainer, currentItem);

        if (useAction.CanUse(useCtx))
        {
            useAction.Use(useCtx);
            return true;
        }

        return false;
    }
}
