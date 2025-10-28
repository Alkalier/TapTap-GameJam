using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class NormalSceneItem : SceneItem
{
    [Header("描述文本")]
    [TextArea] public string examineText;
    protected UnityEvent OnInteract = new UnityEvent();
    public List<Flag> flagConditions;
    public int consumeAp = 1;
    protected override void Init()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateState);
        InitializeInteract();
        InitState();
    }
    protected override void Update()
    {
        base.Update();
    }
    protected override void UpdateState()
    {
        if (isInteractable) return;
        if (!IsFlagReached()) return;
        isInteractable = true;
    }
    public override void Interact()
    {
        GameDataManager.SetCurrentConsumeAp(consumeAp);
        if (GameDataManager.GetCurrentAp() < consumeAp)
        {
            Debug.Log("AP不足，行动失败！");
            //TODO:UI显示AP不足文本


            return;
        }
        
        OnInteract?.Invoke();

        
        if(isPickable)
        {
            //TODO:进入背包
            GameContext.Instance.PackageService.AddItem(itemData.itemId);

            
        }
    }

    protected override bool IsFlagReached()
    {
        foreach (var flag in flagConditions)
        {
            if (!flagService.IsReached(flag))
                return false;
        }
        return true;
    }
    protected virtual void InitState()
    {
        if (isInteractable) return;
        foreach (var flag in flagConditions)
        {
            if (!flagService.IsReached(flag)) return;
        }
        isInteractable = true;
    }
    protected virtual void OnDisable()
    {
        cursorService.SetCursor(lastCursorType);
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, UpdateState);
        OnInteract.RemoveAllListeners();
        cursorService.SetCursor(lastCursorType);
    }

    protected override void DisplayText()
    {       
        if (!(GameDataManager.GetCurrentAp() >= consumeAp)) return;
        
        GameContext.Instance.DiaLogManager.DisplayItemText(examineText,CloseObj);
        
    }
    protected virtual void CloseObj()
    {
        if (obj == null) return;
        obj.SetActive(false);
    }
    protected abstract void InitializeInteract();
}