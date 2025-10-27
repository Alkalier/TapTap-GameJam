using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LivingRoomToCorridor : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToCorridor);
    }
    private void ChangeToCorridor()
    {
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("走廊");
        WwiseManager.PlaySfxOnly(WwiseEvents.DownStairs);
    }
}
