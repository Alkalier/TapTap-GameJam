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
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("玄关");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
