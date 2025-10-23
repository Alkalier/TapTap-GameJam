using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    FlagService flagService;
    void Awake()
    {
        flagService = GameContext.Instance.FlagService;

    }
    void Start()
    {
        FirstTimeInCorridor();
        AtticToCorridorEvent();
    }
    private void FirstTimeInCorridor()
    {
        if (flagService.IsReached("FLG_STAGE01_CORRIDOR_MEET_QI")) return;
        //TODO:第一次进入走廊 小齐对话

        flagService.Reach("FLG_STAGE01_CORRIDOR_MEET_QI");
        
    }
    private void AtticToCorridorEvent()
    {
        if (!flagService.IsReached("FLG_STAGE01_ATTIC_EVENT_MOAO") || flagService.IsReached("FLG_STAGE01_CORRIDOR_RETURN_EVENT")) return;
        //TODO:从阁楼被赶回走廊 播放小齐对话


        flagService.Reach("FLG_STAGE01_CORRIDOR_RETURN_EVENT");
        //TODO:存阶段档，一阶段的档重新存一下，AP为最大值 其他正常存
        
        
        //TODO:日常BGM播放 目前还没做出来
    }

}
