using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class FoyerToLivingRoom : NormalSceneItem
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
