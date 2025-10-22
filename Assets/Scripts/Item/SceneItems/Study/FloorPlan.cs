using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FloorPlan : HotspotSceneItem
{
    [SerializeField] private GameObject FloorPlanFirst;
    [SerializeField] private GameObject FloorPlanSecond;
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(ShowFirst);
        OnInteracts[1].AddListener(ShowSecond);
    }
    private void ShowFirst()
    {
        //TODO:展示特写图一
    }
    private void ShowSecond()
    {
        //TODO:显示特写图二

    }
}
