using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MainGate : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
    }
    protected override void Update()
    {
        if(currentState == 1)
        {
            ConsumeAps[1] = GameDataManager.GetCurrentAp();
        }
        
    }
    private void FirstStage()
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.DoorLocked);
    }
    private void SecondStage()
    {
        flagService.Reach("FLG_STAGE01_FOYER_BANANA_ATTEMPT");
    }
}
