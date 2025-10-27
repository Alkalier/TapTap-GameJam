using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class StorageBox : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(StorageBoxInteract);
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.WoodOpen);
    }
    private void StorageBoxInteract()
    {
        
    }
}
