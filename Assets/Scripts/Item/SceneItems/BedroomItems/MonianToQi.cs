using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class MonianToQi : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToQi);
    }
    private void ChangeToQi()
    {
        SceneController.instance.LoadSceneDirect("Qi's Room");
    }
}