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
        GameDataManager.SetSpecialCameraName("客厅");
        SceneController.instance.LoadSceneWithLoading("SpecialSceneGroup");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
