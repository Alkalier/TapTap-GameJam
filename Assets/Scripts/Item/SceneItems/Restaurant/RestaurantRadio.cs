using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestaurantRadio : HotspotSceneItem
{
    [SerializeField] private GameObject radio;
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
    }
    private void FirstStage()
    {
        //TODO:显示特写物品
    }
    private void SecondStage()
    {
        //TODO:显示特写物品
    }
}
