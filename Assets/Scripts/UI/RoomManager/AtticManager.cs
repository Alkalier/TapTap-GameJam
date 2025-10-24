using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtticManager : MonoBehaviour
{
    FlagService flagService;
    void Awake()
    {
        flagService = GameContext.Instance.FlagService;
        
    }
    void Start()
    {
        
    }
    void OnEnable()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, MoaoInAttic);
    }
    void OnDisable()
    {
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, MoaoInAttic);
        
    }
    private void MoaoInAttic()
    {
        //TODO：补充Flag
        if (flagService.IsReached("FLG_STAGE01_ATTIC_EVENT_MOAO") || !flagService.IsReached("FLG_STAGE01_ATTIC_CLUTTERPILE_CLICK")
            || !flagService.IsReached("FLG_STAGE01_ATTIC_PASSWORDBOX_CLICK") || !flagService.IsReached("FLG_STAGE01_ATTIC_WARDROBE_CLICK")) return;

        //TODO:莫傲出现 对话 对话结束回到Corridor
        GameContext.Instance.DiaLogManager.StartDialog(1, MoveToCorridor);

        flagService.Reach("FLG_STAGE01_ATTIC_EVENT_MOAO");
    }
    
    private void MoveToCorridor()
    {
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("走廊");
    }

}
