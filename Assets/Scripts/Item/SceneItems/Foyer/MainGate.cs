using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainGate : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[0].AddListener(SecondStage);
    }
    private void FirstStage()
    {

    }
    private void SecondStage()
    {
        flagService.Reach("FLG_STAGE01_FOYER_BANANA_ATTEMPT");
    }
}
