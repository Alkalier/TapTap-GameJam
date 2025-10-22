using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdoptionRecord : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        //TODO
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[2].AddListener(ThirdStage);
    }

    private void FirstStage()
    {

    }
    private void SecondStage()
    {

    }
    private void ThirdStage()
    {
        
    }
}
