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
        //TODO:特写户型图

        packageService.AddItem("ITEM_FLOOR_PLAN");
        flagService.Reach("FLG_STAGE01_STUDY_BLUEPRINT");
    }
    private void ThirdState()
    {
        
    }
}