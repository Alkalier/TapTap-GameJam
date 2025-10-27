using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Refrigerator : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Refrigerator);
    }
    private void FirstStage()
    {
        
    }
    private void SecondStage()
    {
        
    }
}
