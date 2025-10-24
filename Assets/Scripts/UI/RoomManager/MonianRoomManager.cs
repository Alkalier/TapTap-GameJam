using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonianRoomManager : MonoBehaviour
{
    private FlagService flagService;    
    private void Awake()
    {
        flagService = GameContext.Instance.FlagService;
    }
    private void Start()
    {
        FirstTimeInRoom();
        if (flagService.IsReached("FLG_STAGE01_COMPLETED")) flagService.Reach("FLG_STAGE02_ENTERED");
    }
    private void FirstTimeInRoom()
    {
        if (flagService.IsReached("FLG_STAGE01_BEDROOM_WAKE")) return;
        //TODO:开场演出

        flagService.Reach("FLG_STAGE01_BEDROOM_WAKE");

    }

}
