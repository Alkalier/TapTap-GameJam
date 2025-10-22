using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class Stage1Paper1 : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
    }
    private void FirstStage()
    {
        if (!isPickable) return;
        PickUp();
        //TODO:如果背包的纸条数小于两个
        if (true)
        {
            //TODO:将纸条收入背包

        }
        else
        {
            //TODO:提示，三条纸条合成钥匙
            
        }
    }
}
