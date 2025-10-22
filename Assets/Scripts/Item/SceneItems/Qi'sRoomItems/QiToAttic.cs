using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class QiToAttic : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToAttic);
    }
    private void ChangeToAttic()
    {
        SceneController.instance.LoadSceneDirect("Attic");
    }
}