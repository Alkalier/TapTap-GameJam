using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoaosKey : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        if(flagService.IsReached("FLG_STAGE01_AO_KEY_PICKED"))
        {
            Destroy(gameObject);
            return;
        }
        OnInteract.AddListener(PickUpKey);
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Key);
    }
    private void PickUpKey()
    {
        flagService.Reach("FLG_STAGE01_AO_KEY_PICKED");
        PickUp();
    }
}
