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
        if(GameStateManager.Instance.GetCurrentGameState() == 2)
        {
            SceneController.instance.LoadSceneWithLoading("Study");
            return;
        }
        GameDataManager.SetSpecialCameraName("客厅");
        SceneController.instance.LoadSceneWithLoading("SpecialSceneGroup");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
