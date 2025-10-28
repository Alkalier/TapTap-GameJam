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
        OnUse?.Invoke();
        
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
        GameContext.Instance.DiaLogManager.DisplayItemText(examineText);
    }

    protected abstract void InitializeUse();
}