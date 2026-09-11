using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New ItemDefinition", menuName ="ItemDefinitions/Base")]
public class ItemDefinition : ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
    public ItemCapability itemCapability;
    [Space]
    public int maxStack;
    [Space]
    public List<UseAction> useActions;

    public bool HasCapability(ItemCapability capability)
    {
        return itemCapability == capability;
    }
}

public enum ItemCapability
{
    NONE,
    TILL,
    WATER
}
