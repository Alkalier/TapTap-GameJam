using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Cranes : HotspotSceneItem
{
    private int _interactCount = 0;
    private string examinet;
    [SerializeField] private GameObject paper;

    protected override void InitializeInteracts()
    {
        examinet = examineText[3];
        paper.SetActive(false);
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[2].AddListener(ThirdStage);
        OnInteracts[3].AddListener(FourthStage);
        OnInteracts[4].AddListener(FifthStage);
        if (flagService.IsReached("FLG_STAGE01_AO_CRANE_INTERACTED04") && !flagService.IsReached("FLG_STAGE01_AO_PAPER2"))
        {
            paper.SetActive(true);
        }
        if (flagService.IsReached("FLG_STAGE01_AO_CRANE_INTERACTED01")) _interactCount = 1;
        else if (flagService.IsReached("FLG_STAGE01_AO_CRANE_INTERACTED02")) _interactCount = 2;
        else if (flagService.IsReached("FLG_STAGE01_AO_CRANE_INTERACTED03")) _interactCount = 3;
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Pagesoft);
    }
    private void FirstStage()
    {
        _interactCount++;
    }
    private void SecondStage()
    {
        _interactCount++;
    }
    private void ThirdStage()
    {
        _interactCount++;
    }
    private void FourthStage()
    {
        if (flagService.IsReached("FLG_STAGE01_AO_CRANE_INTERACTED04")) return;
        _interactCount++;
        examineText[3] = "好像有什么东西突然出现了";
        paper.SetActive(true);

    }
    private void FifthStage()
    {
        
    }
    protected override void DisplayText()
    {
        base.DisplayText();
        if (flagService.IsReached("FLG_STAGE01_AO_CRANE_INTERACTED04")) return;
        switch(_interactCount)
        {
            case 1:
                flagService.Reach("FLG_STAGE01_AO_CRANE_INTERACTED01");
                break;
            case 2:
                flagService.Reach("FLG_STAGE01_AO_CRANE_INTERACTED02");
                break;
            case 3:
                flagService.Reach("FLG_STAGE01_AO_CRANE_INTERACTED03");
                break;
            case 4:
                flagService.Reach("FLG_STAGE01_AO_CRANE_INTERACTED04");
                examineText[3] = examinet;
                break;
        } 

    }
}
