using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QiToCorridor : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToCorridor);
    }
    private void ChangeToCorridor()
    {
        SceneController.instance.LoadSceneDirect("Corridor");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
