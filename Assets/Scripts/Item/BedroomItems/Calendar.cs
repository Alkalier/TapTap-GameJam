using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Calendar : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
        OnInteracts[1].AddListener(SecondState);
        OnInteracts[2].AddListener(ThirdState);
    }

    private void FirstState()
    {
        
    }
    private void SecondState()
    {

    }
    private void ThirdState()
    {
        
    }
    
}
