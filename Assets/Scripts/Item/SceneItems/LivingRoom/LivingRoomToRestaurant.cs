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
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("餐厅");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
