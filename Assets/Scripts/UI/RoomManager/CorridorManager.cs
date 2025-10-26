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
        GameContext.Instance.DiaLogManager.StartDialog(1, null, true);
        flagService.Reach("FLG_STAGE01_CORRIDOR_MEET_QI");
        
    }
    private void AtticToCorridorEvent()
    {
        if (!flagService.IsReached("FLG_STAGE01_ATTIC_EVENT_MOAO") || flagService.IsReached("FLG_STAGE01_CORRIDOR_RETURN_EVENT")) return;
        GameContext.Instance.DiaLogManager.StartDialog(26, null, true);

        flagService.Reach("FLG_STAGE01_CORRIDOR_RETURN_EVENT");
        SaveLoadService.StageSave(GameStateManager.Instance.GetCurrentGameState(), "一阶段存档");
        
        
        //TODO:日常BGM播放 目前还没做出来
    }

}
