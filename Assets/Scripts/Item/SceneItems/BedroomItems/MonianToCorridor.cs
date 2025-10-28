using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class MonianToCorridor : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToCorridor);
    }
    private void ChangeToCorridor()
    {
        if(GameStateManager.Instance.GetCurrentGameState() == 2)
        {
            SceneController.instance.LoadSceneWithLoading("Li's Room");
            return;
        }
        GameDataManager.SetSpecialCameraName("走廊");
        SceneController.instance.LoadSceneWithLoading("SpecialSceneGroup");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}