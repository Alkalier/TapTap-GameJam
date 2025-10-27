using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StudyRoomManager : MonoBehaviour
{
    private FlagService flagService;

    private void Awake()
    {
        flagService = GameContext.Instance.FlagService;
    }
    private void Start()
    {
        FirstTimeInRoom();
    }
    private void FirstTimeInRoom()
    {
        if (!flagService.IsReached("FLG_STAGE01_AP_CLEAR") && !flagService.IsReached("FLG_STAGE01_FIRST_IN_STUDY"))
        {
            GameContext.Instance.DiaLogManager.StartDialog(42, null, true);
            flagService.Reach("FLG_STAGE01_FIRST_IN_STUDY");
        }
    }
}
