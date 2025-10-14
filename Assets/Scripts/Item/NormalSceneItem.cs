using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class NormalSceneItem : SceneItem
{
    protected UnityEvent OnInteract;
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
    
}