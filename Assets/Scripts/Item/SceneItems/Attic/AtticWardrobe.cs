using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtticWardrobe : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[1].AddListener(ThirdStage);

    }
    private void FirstStage()
    {
        flagService.Reach("FLG_STAGE01_ATTIC_SUIT_OBTAINED");
        flagService.Reach("FLG_STAGE01_ATTIC_WARDROBE_CLICK");
        //TODO:衣服到背包中
    }
    private void SecondStage()
    {
        
    }
    private void ThirdStage()
    {
        
    }
    
}
