using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class HotspotPackageItem : PackageItem
{
    public List<UseState> useStates;


    public List<FlagSubList> flagConditions;
    protected List<UnityEvent> OnUses = new List<UnityEvent>();
    protected int currentState = 0;
    protected override void Examine()
    {
        if(hoverTime >= examineTime)
        {
            //TODO:调用UI接口，传入useStates[currentState].examinText，显示介绍

            Debug.Log("展示介绍");

        }
    }
    protected override void Init()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateState);
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateUseState);
        InitializeState();
        InitializeUses();
    }
    protected override void UpdateState()
    {
        while (currentState < flagConditions.Count)
        {
            if (!IsFlagReached()) return;
            Debug.Log($"物品 {itemData.itemName}状态已切换至第{++currentState + 1}阶段");
            canUse = false;
        }
    }
    protected override void UpdateUseState()
    {
        if (canUse) return;
        foreach (var flag in useStates[currentState].useFlagCondition)
        {
            if (!flagService.IsReached(flag))
            {
                Debug.Log($"有条件未完成{flag},背包物品{itemId}无法使用");
                return;
            }
        }
        canUse = true;
        return;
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

        if (useStates[currentState].consumeOnUse)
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
            foreach (var flag in flagConditions[currentState].flags)
            {
                if (!flagService.IsReached(flag)) return;
            }
            currentState++;
        }
    }

    protected bool IsFlagReached()
    {
        foreach (var flag in flagConditions[currentState].flags)
        {
            if (!flagService.IsReached(flag))
            {
                Debug.Log($"有条件未达成，无法切换物品{itemData.itemName}状态");
                return false;
            }
        }
        return true;
    }

    protected virtual void OnDisable()
    {
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, UpdateState);
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, UpdateUseState);
        foreach(var events in OnUses)
        {
            events.RemoveAllListeners();
        }
    }

    [Serializable]
    public class UseState
    {
        [TextArea] public string examineText;
        [TextArea] public string successText;
        [TextArea] public string failureText;
        public List<Flag> useFlagCondition;
        public bool consumeOnUse;
        public int consumeAp = 1;
    }
    public override void ResetItem()
    {
        base.ResetItem();
        currentState = 0;
    }

    protected override void DisplayItemText()
    {
        PackageUI.Instance.packageItemText.text = useStates[currentState].examineText;
        PackageUI.Instance.packageItemText.transform.position = transform.position + new Vector3(0, 25, 0);
        PackageUI.Instance.packageItemText.gameObject.SetActive(true);
    }
    
    protected abstract void InitializeUses();
}