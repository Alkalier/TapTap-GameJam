using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestaurantSchedule : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
    }
    private void FirstStage()
    {
        
    }
}
