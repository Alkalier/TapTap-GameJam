using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class InventoryItem : MonoBehaviour
{
    public ItemData itemData;
    public int stackSize = 1;
    public bool canUse;
    public bool consumeOnUse;
    
    protected FlagService flagService;
    protected virtual void Start()
    {
        flagService = GameContext.Instance.FlagService;
        Init();
    }
    public abstract string Examine();
    public abstract bool Use();
    public abstract bool UpdateUseState();
    public abstract bool UpdateState();
    public virtual void OnRemovedFromInventory() { }
    protected abstract void Init();
    
}