using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonianRoomManager : MonoBehaviour
{
    private FlagService flagService;
    public List<Dialog> dialogs;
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
        if (flagService.IsReached("FLG_STAGE01_ENTERED") && !flagService.IsReached("FLG_STAGE02_ENTERED"))
            GameContext.Instance.DiaLogManager.DisplayItemText(dialogs[0].name,
                 dialogs[0].text, TaskManager.Instance.SetTaskSystemActive, true);

        TaskManager.Instance.UpdateTaskTextWithClear();
    }

}
