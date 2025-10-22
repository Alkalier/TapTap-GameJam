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
        SceneController.instance.LoadSceneDirect("Attic");
    }
}
