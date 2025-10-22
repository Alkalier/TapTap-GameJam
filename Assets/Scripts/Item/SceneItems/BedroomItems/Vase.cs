using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Vase : HotspotSceneItem
{

    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
    }
    
    private void FirstState()
    {
        //TODO:拾取到背包中

        Destroy(this);
    }

}
