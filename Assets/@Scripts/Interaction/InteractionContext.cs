using UnityEngine;

public class InteractionContext
{
    public Interactor Interactor { get; private set; }

    public InventoryContainer InteractorInventory { get; set; }

    public InteractionContext(Interactor interactor)
    {
        Interactor = interactor;
    }
    public InteractionContext(Interactor interactor, InventoryContainer interactorInventory)
    {
        Interactor = interactor;
        InteractorInventory = interactorInventory;
    }
}
