[System.Serializable]
public class ItemInstance
{
    public ItemDefinition itemDefinition;
    public int currentStack;

    public bool IsFull => currentStack >= itemDefinition.maxStack;
    public bool IsEmpty => itemDefinition == null;

    public ItemInstance() : this(null, 0)
    {

    }
    public ItemInstance(ItemDefinition itemDefinition) : this(itemDefinition, 0)
    {
        
        
    }
    public ItemInstance(ItemDefinition itemDefinition, int currentStack)
    {
        this.itemDefinition = itemDefinition;
        this.currentStack = currentStack;
    }

    public UseAction GetUseAction(int index)
    {
        if (itemDefinition == null || itemDefinition.useActions == null || index < 0 || index >= itemDefinition.useActions.Count)
        {
            return null;
        }
        return itemDefinition.useActions[index];
    }
}
