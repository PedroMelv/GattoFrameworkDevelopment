public class UseActionContext
{
    public Interactor interactor;
    public InventoryContainer interactorInventory;
    public ItemInstance useItem;


    public UseActionContext(Interactor interactor, InventoryContainer interactorInventory, ItemInstance useItem)
    {
        this.interactor = interactor;
        this.interactorInventory = interactorInventory;
        this.useItem = useItem;
    }
}
