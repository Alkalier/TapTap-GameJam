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
        SpecialCameraManager.instance.ChangeCamera("客厅");
        // SceneController.instance.LoadSceneDirect("LivingRoom");
    }
}
