using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdoptionRecord : HotspotSceneItem
{
    [SerializeField] private GameObject FirstObj;
    [SerializeField] private GameObject SecondObj;
    [SerializeField] private GameObject ThirdObj;
    protected override void InitializeInteracts()
    {
        //TODO
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[2].AddListener(ThirdStage);
    }

    private void FirstStage()
    {
        //TODO:每个阶段显示不同对应OBJ
    }
    private void SecondStage()
    {
        flagService.Reach("FLG_STAGE02_STUDY_PHOTO_REVIEW");
    }
    private void ThirdStage()
    {
        
    }
}
