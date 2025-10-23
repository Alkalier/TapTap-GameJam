using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtticToCorridor : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToCorridor);
    }
    private void ChangeToCorridor()
    {
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("走廊");
        WwiseManager.Play(WwiseEvents.DownStairs);
    }
}