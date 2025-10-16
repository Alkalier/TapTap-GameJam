using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class HotspotSceneItem : SceneItem
{
    public List<int> ConsumeAps;
    protected List<UnityEvent> OnInteracts;
    public List<List<Flag>> flagConditions;
    protected int currentState = 0;
    public override void UpdateState()
    {
        foreach (var flag in flagConditions[currentState])
        {
            if (!flagService.IsReached(flag))
            {
                Debug.Log($"有条件未达成，无法切换物品{itemData.itemName}状态");
                return;
            }
        }
        Debug.Log($"物品 {itemData.itemName}状态已切换至第{++currentState}阶段");
        return;
    }
    public override void Interact()
    {
        if (!GameDataManager.DecreaseCurrentAp(ConsumeAps[currentState]))
        {
            Debug.Log("AP不足，行动失败！");
            //TODO:UI显示AP不足文本


            return;
        }
        OnInteracts[currentState]?.Invoke();
    }
    
    protected virtual void InitializeState()
    {
        currentState = 0;
        while(currentState < flagConditions.Count)
        {
            foreach (var flag in flagConditions[currentState])
            {
                if (!flagService.IsReached(flag)) return;
            }
            currentState++;
        }
    }

    protected abstract void InitializeInteracts();
    protected abstract void InitializeConditions();
}
