using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class QiToMonian : NormalSceneItem
{    

    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToMonian);
    }
    private void ChangeToMonian()
    {
        SceneController.instance.LoadSceneDirect("Monian's Room");
    }
}