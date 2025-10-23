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
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("客厅");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
