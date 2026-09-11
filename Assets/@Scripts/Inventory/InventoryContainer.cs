using System;
using UnityEngine;

public abstract class InventoryContainer : MonoBehaviour
{
    [SerializeField] private uint maxSlots = 6;

    protected int selectedSlotIndex = -1;
    public int SelectedSlotIndex
    {
        get => selectedSlotIndex;
        set
        {
            if (value < 0 || value >= maxSlots)
            {
                Debug.LogWarning("Selected slot index is out of bounds.");
                return;
            }
            selectedSlotIndex = value;

            OnInventoryChanged?.Invoke(this);
        }
    }

    private ItemInstance[] items;

    public event Action<InventoryContainer> OnInventoryChanged;

    //public event Action<int> OnItemChanged;

    public event Action<int> OnItemAdded;
    public event Action<int> OnItemRemoved;


    protected virtual void Awake()
    {
        OnItemAdded += (slotIndex) => OnInventoryChanged?.Invoke(this);
        OnItemRemoved += (slotIndex) => OnInventoryChanged?.Invoke(this);
    }


    public virtual void InitializeContainer()
    {
        items = new ItemInstance[maxSlots];

        for (int i = 0; i < items.Length; i++)
        {
            items[i] = new ItemInstance();
        }

        OnInventoryChanged?.Invoke(this);
    }

    public virtual void AddItems(ItemDefinition[] itemsToAdd)
    {
        foreach (var item in itemsToAdd)
        {
            AddItem(item);
        }
    }

    public virtual bool AddItem(ItemDefinition item)
    {
        return AddItem(new ItemInstance(item, 1));
    }
    public virtual bool AddItem(ItemInstance item)
    {
        int freeSlotIndex = FindFreeSlot(item.itemDefinition);

        if(freeSlotIndex == -1)
        {
            Debug.LogWarning("No free slot available to add the item.");
            return false;
        }

        ItemInstance slot = items[freeSlotIndex];

        bool added = false;

        if (slot.IsEmpty)
        {
            items[freeSlotIndex] = item;
        }
        else
        {
            slot.currentStack += item.currentStack;
        }

        OnItemAdded?.Invoke(freeSlotIndex);

        return true;
    }
    
    public virtual bool RemoveItem(ItemDefinition item, int amount)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null && items[i].itemDefinition == item)
            {
                if (items[i].currentStack >= amount)
                {
                    items[i].currentStack -= amount;
                    if (items[i].currentStack == 0)
                    {
                        items[i] = null;
                    }

                    OnItemRemoved?.Invoke(i);

                    return true;
                }
                else
                {
                    Debug.LogWarning("Not enough items to remove.");
                    return false;
                }
            }
        }
        Debug.LogWarning("Item not found in inventory.");
        return false;
    }

    public virtual void ClearInventory()
    {
        for (int i = 0; i < items.Length; i++)
        {
            items[i] = null;
            OnItemRemoved?.Invoke(i);
        }
    }

    public virtual void NextSlot()
    {
        SelectedSlotIndex = (selectedSlotIndex + 1) % items.Length;
    }
    public virtual void PreviousSlot()
    {
        SelectedSlotIndex = (selectedSlotIndex - 1 + items.Length) % items.Length;
    }

    public ItemInstance[] GetItems()
    {
        return items;
    }
    public ItemInstance GetItem(int index)
    {
        if (index < 0 || index >= items.Length)
        {
            Debug.LogWarning("Index out of bounds.");
            return null;
        }
        return items[index];
    }
    public ItemInstance GetSelectedItem()
    {
        if (selectedSlotIndex < 0 || selectedSlotIndex >= items.Length)
        {
            Debug.LogWarning("Selected slot index is out of bounds.");
            return null;
        }
        return items[selectedSlotIndex];
    }
    public virtual void SetMaxSlots(uint newMaxSlots)
    {
        ItemInstance[] newItems = new ItemInstance[newMaxSlots];

        for (int i = 0; i < newItems.Length; i++)
        {
            if (i < items.Length && items[i] != null)
            {
                newItems[i] = items[i];
            }
        }

        maxSlots = newMaxSlots;
        items = newItems;
    }

    private int FindFreeSlot(ItemDefinition item)
    {
        //Search for an existing stack of the same item that is not full
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null && items[i].itemDefinition == item)
            {
                return i;
            }
        }

        //Search for an empty slot
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].IsEmpty)
            {
                return i;
            }
        }

        return -1;
    }

}
