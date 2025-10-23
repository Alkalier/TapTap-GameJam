using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class FrameMarks : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(FirstState);
    }
    private void FirstState()
    {

    }
}