using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiRoom : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToLi);
    }
    private void ChangeToLi()
    {
        SceneController.instance.LoadSceneWithLoading("Li's Room");
        WwiseManager.Play(WwiseEvents.OpenDoor);
    }
}
