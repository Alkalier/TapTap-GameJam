using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PasswordBox : HotspotSceneItem
{
    [SerializeField] private GameObject passwordBoxBefore;
    [SerializeField] private GameObject passwordBoxAfter;
    [SerializeField] private PasswordUI passwordUI;
    [SerializeField] private RectTransform startPos;
    [SerializeField] private RectTransform endPos;
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(ShowPasswordBoxBefore);
        OnInteracts[1].AddListener(ShowPasswordBoxAfter);
    }
    private void ShowPasswordBoxBefore()
    {
        flagService.Reach("FLG_STAGE01_ATTIC_PASSWORDBOX_CLICK");
        //TODO:未破解的密码盒特写出现   
        DOTweenUIUtility.UI_MoveAndFadeIn(passwordUI.gameObject, startPos, endPos);
    }
    private void ShowPasswordBoxAfter()
    {
        //TODO:已破解的密码盒特写出现
    }
    
    protected override void DisplayText()
    {
        if (!(GameDataManager.GetCurrentAp() >= ConsumeAps[currentState])) return;
        GameContext.Instance.DiaLogManager.DisplayItemText(itemData.name, examineText[currentState], MoaoInAttic);
    }

    private void MoaoInAttic()
    {
        //TODO：补充Flag
        if (flagService.IsReached("FLG_STAGE01_ATTIC_EVENT_MOAO") || !flagService.IsReached("FLG_STAGE01_ATTIC_CLUTTERPILE_CLICK")
            || !flagService.IsReached("FLG_STAGE01_ATTIC_PASSWORDBOX_CLICK") || !flagService.IsReached("FLG_STAGE01_ATTIC_WARDROBE_CLICK")) return;
        
        GameContext.Instance.DiaLogManager.StartDialog(19, MoveToCorridor, true);

        DOTweenUIUtility.UI_FadeOut(passwordUI.gameObject, 1);
        flagService.Reach("FLG_STAGE01_ATTIC_EVENT_MOAO");
    }
    
    private void MoveToCorridor()
    {
        GameDataManager.SetSpecialCameraName("走廊");
        SceneController.instance.LoadSceneWithLoading("SpecialSceneGroup");
    }
}
