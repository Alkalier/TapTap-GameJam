using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LivingRoomToRestaurant : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToRestaurant);
    }
    private void ChangeToRestaurant()
    {
        //TODO:运动模糊转场
        SceneController.instance.LoadSceneDirect("Restaurant");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
