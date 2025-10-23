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
        SceneController.instance.LoadSceneDirect("Corridor");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
