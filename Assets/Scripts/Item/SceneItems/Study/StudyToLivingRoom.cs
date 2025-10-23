using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class StudyToLivingRoom : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToLivingRoom);
    }
    private void ChangeToLivingRoom()
    {
        SceneController.instance.LoadSceneDirect("LivingRoom");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
