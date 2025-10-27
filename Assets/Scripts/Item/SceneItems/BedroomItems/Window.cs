using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Window : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() => { });
        
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.WindowSlap);
    }    protected override void InitState()
    {
        base.InitState();
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
}
