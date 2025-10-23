using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Window : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() => { }); 
    }
}
