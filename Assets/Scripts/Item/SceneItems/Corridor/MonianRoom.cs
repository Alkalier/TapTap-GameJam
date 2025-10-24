using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonianRoom : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToMonian);
    }
    private void ChangeToMonian()
    {
        SceneController.instance.LoadSceneDirect("Monian's Room");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
