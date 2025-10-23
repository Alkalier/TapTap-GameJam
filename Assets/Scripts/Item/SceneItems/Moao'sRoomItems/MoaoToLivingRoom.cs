using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class MoaoToLivingRoom : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToLivingRoom);
    }
    private void ChangeToLivingRoom()
    {
        SceneController.instance.LoadSceneDirect("Living Room");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
