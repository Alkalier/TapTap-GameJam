using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class InventoryItem : MonoBehaviour
{
    [HideInInspector] public ItemData itemData;
    public int stackSize = 1;
    public bool canUse;
    public bool consumeOnUse;
    
    protected FlagService flagService;
    public virtual void Initialize(ItemData data)
    {
        itemData = data;
        name = data.itemName;
    }
    public abstract string Examine();
    public abstract bool Use();
    public abstract bool UpdateUseState();
    public abstract bool UpdateState();
    public virtual void OnRemovedFromInventory() { }
    
}