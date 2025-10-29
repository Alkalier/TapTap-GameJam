using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wardrobe : NormalSceneItem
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
        WwiseManager.PlaySfxOnly(WwiseEvents.WoodOpen);
    }

    protected override void UpdateState()
    {
        base.UpdateState();
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            Hide();
            isInteractable = false;
        }
    }
    
}
