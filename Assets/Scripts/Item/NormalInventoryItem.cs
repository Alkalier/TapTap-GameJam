using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class NormalInventoryItem : InventoryItem
{
    [Header("描述文本")]
    [TextArea] public string examineText;
    [Header("使用设置")]
    [TextArea] public string useSuccessText;
    [TextArea] public string useFailedText;
    protected UnityEvent OnUse;
    public List<Flag> flagConditions;
    public int consumeAp;

    public override bool Use()
    {
        if (!canUse)
        {
            //TODO:UI显示使用失败文本

            Debug.Log($"物品{itemData.itemName} 无法使用，使用失败！");
            return false;
        }
        //TODO:UI显示使用成功文本
        
        if (!GameDataManager.DecreaseCurrentAp(consumeAp))
        {
            Debug.Log("AP不足，行动失败！");
            //TODO:UI显示AP不足文本


            return false;
        }
        OnUse?.Invoke();
        if (consumeOnUse)
        {
            //TODO:在背包中消耗该物品


        }
        return true;
    }
    public override bool UpdateUseState()
    {
        if (canUse) return false;
        foreach (var flag in flagConditions)
        {
            if (!flagService.IsReached(flag)) return false;
        }
        canUse = true;
        return false;
    }
    public override bool UpdateState()
    {
        return false;
    }
    public override string Examine()
    {
        return examineText;
    }
    
    protected abstract void InitializeUse();
}