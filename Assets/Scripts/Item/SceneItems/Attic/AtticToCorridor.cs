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
        //TODO:更改为动态模糊切换
        SceneController.instance.LoadSceneDirect("Corridor");
        WwiseManager.Play(WwiseEvents.DownStairs);
    }
}