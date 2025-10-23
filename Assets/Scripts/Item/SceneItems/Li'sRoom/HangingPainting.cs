using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HangingPainting : HotspotSceneItem
{
    private int _interactCount = 0;
    private string examinet;
    [SerializeField] private GameObject paper;
    protected override void InitializeInteracts()
    {
        paper.SetActive(false);
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        examinet = examineText[0];
        if(flagService.IsReached("FLG_STAGE01_LI_FRAME_TOUCHED") && !flagService.IsReached("FLG_STAGE01_LI_PAPER3"))
        {
            paper.SetActive(true);
        }
    }
    private void FirstStage()
    {
        _interactCount++;
        if (_interactCount == 4 && !flagService.IsReached("FLG_STAGE01_LI_FRAME_TOUCHED"))
        {
            examineText[0] = "好像有什么东西突然出现了";
            flagService.Reach("FLG_STAGE01_LI_FRAME_TOUCHED");
            paper.SetActive(true);
        }
        else examineText[0] = examinet;
    }
    private void SecondStage()
    {
        
        
    }
}
