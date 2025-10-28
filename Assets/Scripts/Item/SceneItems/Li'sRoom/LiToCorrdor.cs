using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiToCorrdor : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToCorrdor);
    }
    private void ChangeToCorrdor()
    {
        if(GameStateManager.Instance.GetCurrentGameState() == 2)
        {
            SceneController.instance.LoadSceneWithLoading("Qi's Room");
            return;
        }
        GameDataManager.SetSpecialCameraName("走廊");
        SceneController.instance.LoadSceneWithLoading("SpecialSceneGroup");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
