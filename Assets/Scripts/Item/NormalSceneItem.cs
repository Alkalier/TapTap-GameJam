using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class NormalSceneItem : SceneItem
{
    protected UnityEvent OnInteract;
    public List<string> interactFlag;
    public int consumeAp;
    public override bool UpdateState()
    {
        return false;
    }
    public override void Interact()
    {
        OnInteract?.Invoke();
    }
    protected abstract void InitializeInteract();
    
    public virtual bool IsFlagReached()
    {
        foreach (var flag in interactFlag)
        {
            if (!flagService.IsReached(flag))
                return false;
        }
        return true;
    }
}