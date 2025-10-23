using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LivingRoomToFoyer : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToFoyer);
    }
    private void ChangeToFoyer()
    {
        //TODO:运动模糊转场
        SceneController.instance.LoadSceneDirect("Foyer");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
