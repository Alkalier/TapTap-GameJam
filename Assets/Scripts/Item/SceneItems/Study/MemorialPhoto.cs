using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MemorialPhoto : HotspotSceneItem
{
    [SerializeField] private GameObject FirstPhoto;
    [SerializeField] private GameObject SecondPhoto;
    protected override void InitializeInteracts()
    {
        //TODO
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
        OnInteracts[0].AddListener(SecondState);
    }

    private void FirstState()
    {
        //TODO:显示特写图片（正常版本）


    }
    
    private void SecondState()
    {
        //TODO:显示特写图片(第二版)
        if (flagService.IsReached("FLG_STAGE02_STUDY_PHOTO_REVIEW")) return;
        flagService.Reach("FLG_STAGE02_STUDY_PHOTO_REVIEW");
    }
}
