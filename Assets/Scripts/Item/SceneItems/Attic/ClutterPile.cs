using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClutterPile : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() =>
        {
            flagService.Reach("FLG_STAGE01_ATTIC_CLUTTERPILE_CLICK");
        });
        
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Rummuge);
    }
    protected override void InitState()
    {
        base.InitState();
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    protected override void DisplayText()
    {
        if (!(GameDataManager.GetCurrentAp() >= consumeAp)) return;
        GameContext.Instance.DiaLogManager.DisplayItemText(examineText, MoaoInAttic);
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
