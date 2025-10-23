using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attic : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToAttic);
    }
    private void ChangeToAttic()
    {
        //TODO:动态模糊转场
        SceneController.instance.LoadSceneDirect("Attic");
        WwiseManager.Play(WwiseEvents.DownStairs);
    }
}
