using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestaurantToLivingRoom : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToLivingRoom);
    }
    private void ChangeToLivingRoom()
    {
        //TODO:运动模糊转场
        SceneController.instance.LoadSceneDirect("Living Room");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
