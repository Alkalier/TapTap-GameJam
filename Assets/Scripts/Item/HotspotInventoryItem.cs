using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class HotspotInventoryItem : InventoryItem
{
    public List<UseState> useStates;


    public List<List<Flag>> flagConditions;
    protected List<UnityEvent> OnUses;
    protected int currentState = 0;
    public override string Examine()
    {
        return useStates[currentState].examineTexts;
    }
    public override bool UpdateState()
    {
        foreach (var flag in flagConditions[currentState])
        {
            if (!flagService.IsReached(flag))
            {
                Debug.Log($"有条件未达成，无法切换物品{itemData.itemName}状态");
                return false;
            }
        }
        Debug.Log($"物品 {itemData.itemName}状态已切换至第{++currentState}阶段");
        return true;
    }
    public override bool Use()
    {
        if (!canUse)
        {
            //TODO:UI显示使用失败文本


            Debug.Log($"物品{itemData.itemName} 无法使用，使用失败！");
            return false;
        }

        if (!GameDataManager.DecreaseCurrentAp(useStates[currentState].consumeAp))
        {
            Debug.Log("AP不足，行动失败！");
            //TODO:UI显示AP不足文本


            return false;
        }

        OnUses[currentState]?.Invoke();

        if (consumeOnUse)
        {
            //TODO:在背包中消耗该物品


        }
        return true;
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

    public class UseState
    {
        [TextArea] public string examineTexts;
        [TextArea] public string successTest;
        [TextArea] public string failureText;
        public bool consumeOnUse;
        public int consumeAp;
    }
    
    
    protected abstract void InitializeConditions();
    protected abstract void InitializeUses();
}