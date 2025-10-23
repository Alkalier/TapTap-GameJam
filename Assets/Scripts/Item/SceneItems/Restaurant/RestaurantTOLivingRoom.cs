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
        SpecialCameraManager.instance.ChangeCamera("客厅");
        // SceneController.instance.LoadSceneDirect("Living Room");
    }
}
