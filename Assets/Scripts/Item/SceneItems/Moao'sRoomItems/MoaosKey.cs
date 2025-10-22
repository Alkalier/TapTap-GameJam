using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoaosKey : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(PickUpKey);
    }
    private void PickUpKey()
    {
        flagService.Reach("FLG_STAGE01_AO_KEY_PICKED");
        Destroy(gameObject);
    }
}
