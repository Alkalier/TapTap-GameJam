using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class MonianRoomManager : MonoBehaviour
{
    private FlagService flagService;
    public List<Dialog> dialogs;
    public GameObject WhiteImage;
    public float whiteFadeOutDuration = 3f;
    private void Awake()
    {
        WhiteImage.SetActive(false);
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
            GameContext.Instance.DiaLogManager.DisplayItemText(dialogs[0].name, dialogs[0].text);
        if(flagService.IsReached("FLG_STAGE03_COMPLETED") && !flagService.IsReached("FLG_STAGE04_ENTERED"))
        {
            WhiteImage.SetActive(true);
            flagService.Reach("FLG_STAGE04_ENTERED");
            DOTweenUIUtility.UI_FadeOut(WhiteImage, whiteFadeOutDuration);
            Debug.Log("进入第四阶段");
            SaveLoadService.StageSave(4, "四阶段存档");
        }
            GameContext.Instance.DiaLogManager.DisplayItemText(dialogs[0].name,
                 dialogs[0].text, TaskManager.Instance.SetTaskSystemActive, true);
    }

}
