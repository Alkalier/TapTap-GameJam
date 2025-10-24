using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AtticWardrobe : HotspotSceneItem
{
    public void Awake()
    {
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "SpecialSceneGroup") gameObject.SetActive(false);
        }
        else
        {
            if(SceneManager.GetActiveScene().name != "Monian's Room") gameObject.SetActive(false);
        }
    }
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[1].AddListener(ThirdStage);

    }
    private void FirstStage()
    {
        flagService.Reach("FLG_STAGE01_ATTIC_SUIT_OBTAINED");
        flagService.Reach("FLG_STAGE01_ATTIC_WARDROBE_CLICK");
        //TODO:衣服到背包中
    }
    private void SecondStage()
    {
        
    }
    private void ThirdStage()
    {
        
    }
    
}
