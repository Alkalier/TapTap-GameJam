using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class HotspotSceneItem : SceneItem
{
    [Header("描述文本")]
    [TextArea] public List<string> examineText;
    [Header("AP设置")]
    public List<int> ConsumeAps;
    protected List<UnityEvent> OnInteracts = new List<UnityEvent>();
    public List<FlagSubList> flagConditions;
    public List<Flag> interactFlagConditions;
    protected int currentState = 0;
    protected override void Init()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateState);
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateInteractState);
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        InitializeInteracts();
        InitializeState();
        
    }
    protected override void UpdateState()
    {
        while (currentState < flagConditions.Count)
        {
            if (!IsFlagReached()) return;
            BeforeStateChange?.Invoke();
            Debug.Log($"物品 {itemData.itemName}状态已切换至第{++currentState + 1}阶段");
            AfterStateChange?.Invoke();
        }
    }
    protected virtual void UpdateInteractState()
    {
        if (isInteractable) return;
        foreach(var flag in interactFlagConditions)
        {
            if (!IsInteractFlagReached()) return;
            isInteractable = true;
            Debug.Log($"物品{itemData.itemName}可交互！");
        }
    }
    protected override bool IsFlagReached()
    {
        foreach (var flag in flagConditions[currentState].flags)
        {
            if (!flagService.IsReached(flag))
            {
                //Debug.Log($"有条件未达成，无法切换物品{itemData.itemName}状态");
                return false;
            }
        }
        return true;
    }
    protected virtual bool IsInteractFlagReached()
    {
        foreach (var flag in interactFlagConditions)
        {
            if (!flagService.IsReached(flag))
            {
                //Debug.Log($"有条件未达成，无法切换物品{itemData.itemName}状态");
                return false;
            }
        }
        return true;
    }
    public override void Interact()
    {
        GameDataManager.SetCurrentConsumeAp(ConsumeAps[currentState]);
        if (GameDataManager.GetCurrentAp() < ConsumeAps[currentState])
        {
            Debug.Log($"AP为{GameDataManager.GetCurrentAp()}");
            Debug.Log("AP不足，行动失败！");
            return;
        }
        
        OnInteracts[currentState]?.Invoke();
    }
    protected virtual void OnDisable()
    {
        cursorService.SetCursor(lastCursorType);
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, UpdateState);
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, UpdateInteractState);
        foreach(var events in OnInteracts)
        {
            events.RemoveAllListeners();
        }
    }
    protected virtual void InitializeState()
    {
        currentState = 0;
        while (currentState < flagConditions.Count)
        {
            foreach (var flag in flagConditions[currentState].flags)
            {
                if (!flagService.IsReached(flag)) return;
            }
            BeforeStateChange?.Invoke();
            currentState++;
            AfterStateChange?.Invoke();
        }
        if (isInteractable) return;
        foreach (var flag in interactFlagConditions)
        {
            if (!flagService.IsReached(flag)) return;
        }
        isInteractable = true;
    }

    protected override void DisplayText()
    {
        if (!(GameDataManager.GetCurrentAp() >= ConsumeAps[currentState])) return;
        GameContext.Instance.DiaLogManager.DisplayItemText(examineText[currentState], CloseObj);
    }
    public override void ResetItem()
    {
        base.ResetItem();
        currentState = 0;
    }
    protected virtual void CloseObj()
    {
        if (obj == null) return;
        obj.SetActive(false);
    }
    protected abstract void InitializeInteracts();
    protected UnityEvent BeforeStateChange = new UnityEvent();
    protected UnityEvent AfterStateChange = new UnityEvent();
}
