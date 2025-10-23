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
        FirstTimeInAttic();
    }
    void OnEnable()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, MoaoInAttic);
    }
    void OnDisable()
    {
        EventCenter.RemoveListener(GameEvents.OnFlagChanged, MoaoInAttic);
        
    }
    private void FirstTimeInAttic()
    {
        if (flagService.IsReached("FLG_STAGE01_ATTIC_ENTERED")) return;
        //TODO:第一次进入阁楼 启用提示（不知道是啥 之后可能会删）

        flagService.Reach("FLG_STAGE01_ATTIC_ENTERED");

    }
    private void MoaoInAttic()
    {
        //TODO：补充Flag
        if (flagService.IsReached("FLG_STAGE01_ATTIC_EVENT_MOAO") || !flagService.IsReached("FLG_STAGE01_ATTIC_CLUTTERPILE_CLICK")
            || !flagService.IsReached("FLG_STAGE01_ATTIC_PASSWORDBOX_CLICK") || !flagService.IsReached("FLG_STAGE01_ATTIC_WARDROBE_CLICK")) return;

        //TODO:莫傲出现 对话 对话结束回到Corridor
        
        flagService.Reach("FLG_STAGE01_ATTIC_EVENT_MOAO");
    }

}
