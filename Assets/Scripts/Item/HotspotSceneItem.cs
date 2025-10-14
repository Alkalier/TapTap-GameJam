using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class HotspotSceneItem : SceneItem
{
    public List<int> ConsumeAps;
    protected List<UnityEvent> OnInteracts;
    protected List<List<Flag>> flagConditions;
    protected int currentState = 0;
    public override bool UpdateState()
    {
        foreach (var flags in flagConditions[currentState])
        {
            if (!flags.isReached)
            {
                Debug.Log($"有条件未达成，无法切换物品{itemData.itemName}状态");
                return false;
            }
        }
        Debug.Log($"物品 {itemData.itemName}状态已切换至第{++currentState}阶段");
        return true;
    }
    public override void Interact()
    {
        OnInteracts[currentState]?.Invoke();
    }
    protected abstract void InitializeInteracts();
    protected abstract void InitializeConditions();
    protected abstract void InitializeState();

}
/// <summary>
/// Flag系统还没出来 代替一下
/// </summary>
public class Flag
{
    public bool isReached;
}