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
        SceneController.instance.LoadSceneDirect("Corridor");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}