using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClutterPile : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() => { flagService.Reach("FLG_STAGE01_ATTIC_CLUTTERPILE_CLICK"); });
        
    }
}
