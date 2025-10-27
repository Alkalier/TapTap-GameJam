using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AtticToCorridor : NormalSceneItem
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