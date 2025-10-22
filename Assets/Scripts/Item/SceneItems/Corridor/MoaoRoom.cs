using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoaoRoom : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToMoao);
    }
    private void ChangeToMoao()
    {
        SceneController.instance.LoadSceneDirect("Moao's Room");
    }
}
