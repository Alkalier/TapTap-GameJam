using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class StudyWardrobe : HotspotSceneItem
{
    [SerializeField] private GameObject FloorPlan;
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
        OnInteracts[0].AddListener(SecondState);
    }
    private void FirstState()
    {

    }
    private void SecondState()
    {
        //TODO:特写户型图

        //TODO:将户型图收入背包

        //TODO:Reach对应flag
    }
}