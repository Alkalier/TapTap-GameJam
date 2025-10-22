using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MemorialPhoto : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        //TODO
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
    }

    private void FirstState()
    {
        //TODO:显示特写图片（正常版本）

        DisplayText();
    }
}
