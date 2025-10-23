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
        //TODO:运动模糊转场
        SceneController.instance.LoadSceneDirect("LivingRoom");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
