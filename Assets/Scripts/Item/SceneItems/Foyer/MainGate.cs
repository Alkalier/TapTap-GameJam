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
    private void FirstStage()
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.DoorLocked);
    }
    private void SecondStage()
    {
        if(flagService.IsReached("FLG_STAGE01_PAPERS_COMBINED")
            && flagService.IsReached("FLG_STAGE01_STUDY_BLUEPRINT"))
        {
            GameDataManager.SetCurrentAp(0);
        }
        flagService.Reach("FLG_STAGE01_FOYER_BANANA_ATTEMPT");
    }
}
