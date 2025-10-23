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
        SpecialCameraManager.instance.ChangeCamera("餐厅");
        SceneController.instance.LoadSceneDirect("Restaurant");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
