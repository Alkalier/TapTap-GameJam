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
        //TODO:运动模糊转场
        SceneController.instance.LoadSceneDirect("Corridor");
        WwiseManager.Play(WwiseEvents.DownStairs);
    }
}
