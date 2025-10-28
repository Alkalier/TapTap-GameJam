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
        OnInteracts[1].AddListener(FirstState);
        OnInteracts[2].AddListener(SecondState);
        OnInteracts[3].AddListener(ThirdState);
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.WoodOpen);
    }
    private void FirstState()
    {
        flagService.Reach("FLG_STAGE01_FIRST_CLICK_WARDROBE");
        
    }
    private void SecondState()
    {
        obj = FloorPlan;
        packageService.AddItem("ITEM_FLOOR_PLAN");
    }
    protected override void DisplayText()
    {
        base.DisplayText();
        if (!flagService.IsReached("FLG_STAGE01_STUDY_BLUEPRINT") && flagService.IsReached("FLG_STAGE01_AO_KEY_PICKED"))
        {
            
            flagService.Reach("FLG_STAGE01_STUDY_BLUEPRINT");
        }
    }
    private void ThirdState()
    {
        
    }
}