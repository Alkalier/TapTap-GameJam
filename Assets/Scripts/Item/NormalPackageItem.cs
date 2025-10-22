using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class NormalPackageItem : PackageItem
{
    [Header("描述文本")]
    [TextArea] public string examineText;
    [Header("使用设置")]
    [TextArea] public string useSuccessText;
    [TextArea] public string useFailedText;
    public bool consumeOnUse;
    protected UnityEvent OnUse = new UnityEvent();
    public List<Flag> flagConditions;
    public int consumeAp;
    /// <summary>
    /// 使用该物品，绑定到UI事件
    /// </summary>
    /// <returns></returns>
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
    protected override void Init()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateUseState);
        InitializeUse();
    }
    protected override void UpdateUseState()
    {
        if (canUse) return;
        foreach (var flag in flagConditions)
        {
            if (!flagService.IsReached(flag)) return;
        }
        canUse = true;
        return;
    }
    protected override void UpdateState()
    {
        return;
    }
    protected override void Examine()
    {
        if(hoverTime >= examineTime)
        {
            //TODO:调用UI接口，传入examineText，显示介绍

            Debug.Log("展示介绍");

        }
    }
    protected virtual void OnDisable()
    {
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, UpdateUseState);
    }

    protected override void DisplayItemText()
    {
        PackageUI.Instance.packageItemText.text = examineText;
        PackageUI.Instance.packageItemText.transform.position = transform.position + new Vector3(0, 25, 0);
        PackageUI.Instance.packageItemText.gameObject.SetActive(true);
    }
    
    protected abstract void InitializeUse();
}