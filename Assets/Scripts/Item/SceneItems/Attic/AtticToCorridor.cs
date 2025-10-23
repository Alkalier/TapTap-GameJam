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
        //TODO:删除下行
        GameDataManager.SetSpecialCameraName("走廊");
        SceneController.instance.LoadSceneDirect("SpecialSceneGroup");
        WwiseManager.Play(WwiseEvents.DownStairs);
    }
}