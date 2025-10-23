using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonianRoomManager : MonoBehaviour
{
    FlagService flagService;    
    void Awake()
    {
        flagService = GameContext.Instance.FlagService;
        
    }
    void Start()
    {
        FirstTimeInRoom();
    }
    private void FirstTimeInRoom()
    {
        if (flagService.IsReached("FLG_STAGE01_BEDROOM_WAKE")) return;
        //TODO:开场演出

        flagService.Reach("FLG_STAGE01_BEDROOM_WAKE");

    }

}
