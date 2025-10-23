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
        OnInteracts[0].AddListener(SecondState);
        OnInteracts[0].AddListener(ThirdState);
    }
    private void FirstState()
    {

    }
    private void SecondState()
    {
        //TODO:特写户型图

        //TODO:将户型图收入背包
        packageService.AddItem("FloorPlan");
        flagService.Reach("FLG_STAGE01_STUDY_BLUEPRINT");
    }
    private void ThirdState()
    {
        
    }
}