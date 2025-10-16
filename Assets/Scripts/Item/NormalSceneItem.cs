using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class NormalSceneItem : SceneItem
{
    protected UnityEvent OnInteract = new UnityEvent();
    public List<Flag> flagConditions;
    public int consumeAp;
    protected override void Init()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateState);
    }
    protected override void Update()
    {
        base.Update();
    }
    public override void UpdateState()
    {
        if (isInteractable) return;
        foreach (var flag in flagConditions)
        {
            if (!flagService.IsReached(flag))
            {
                return;
            }
        }
        isInteractable = true;
    }
    public override void Interact()
    {
        if (!GameDataManager.DecreaseCurrentAp(consumeAp))
        {
            Debug.Log("AP不足，行动失败！");
            //TODO:UI显示AP不足文本


            return;
        }
        OnInteract?.Invoke();
    }

    public virtual bool IsFlagReached()
    {
        foreach (var flag in flagConditions)
        {
            if (!flagService.IsReached(flag))
                return false;
        }
        return true;
    }

    
    protected abstract void InitializeInteract();
}