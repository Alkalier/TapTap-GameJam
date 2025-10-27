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
            if (SceneManager.GetActiveScene().name != "SpecialSceneGroup") Hide();
        }
        else
        {
            if (SceneManager.GetActiveScene().name != "Monian's Room") Hide();
        }

    }
    
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.WoodOpen);
    }
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[1].AddListener(ThirdStage);
        
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    protected override void InitializeState()
    {
        base.InitializeState();
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    private void FirstStage()
    {
        flagService.Reach("FLG_STAGE01_ATTIC_WARDROBE_CLICK");
        //TODO:衣服到背包中
        packageService.AddItem("ITEM_SUIT_ATTIC");
    }
    private void SecondStage()
    {
        
    }
    private void ThirdStage()
    {

    }

    protected override void DisplayText()
    {
        if (!(GameDataManager.GetCurrentAp() >= ConsumeAps[currentState])) return;
        GameContext.Instance.DiaLogManager.DisplayItemText(examineText[currentState], MoaoInAttic);
        
        if(!flagService.IsReached("FLG_STAGE01_ATTIC_SUIT_OBTAINED"))
            flagService.Reach("FLG_STAGE01_ATTIC_SUIT_OBTAINED");
    }
    
    private void MoaoInAttic()
    {
        //TODO：补充Flag
        if (flagService.IsReached("FLG_STAGE01_ATTIC_EVENT_MOAO") || !flagService.IsReached("FLG_STAGE01_ATTIC_CLUTTERPILE_CLICK")
            || !flagService.IsReached("FLG_STAGE01_ATTIC_PASSWORDBOX_CLICK") || !flagService.IsReached("FLG_STAGE01_ATTIC_WARDROBE_CLICK")) return;
        
        GameContext.Instance.DiaLogManager.StartDialog(20, MoveToCorridor, true);

        flagService.Reach("FLG_STAGE01_ATTIC_EVENT_MOAO");
    }
    
    private void MoveToCorridor()
    {
        GameDataManager.SetSpecialCameraName("走廊");
        SceneController.instance.LoadSceneWithLoading("SpecialSceneGroup");
    }
    
}
