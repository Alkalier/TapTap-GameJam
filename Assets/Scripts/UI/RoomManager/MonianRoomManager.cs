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
    public float stage_4_WaitingDuration = 2f;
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
            GameContext.Instance.DiaLogManager.DisplayItemText(dialogs[0].name,
                 dialogs[0].text, TaskManager.Instance.SetTaskSystemActive, true);
        if (flagService.IsReached("FLG_STAGE03_COMPLETED") && !flagService.IsReached("FLG_STAGE04_ENTERED"))
        {
            WhiteImage.SetActive(true);
            StartCoroutine(Stage_4_Start());
        }

        if (flagService.IsReached("FLG_STAGE02_ENTERED") && !flagService.IsReached("FLG_STAGE04_ENTERED"))
        {
            //TODO:二阶段莫念自言自语
        }

    }
    private IEnumerator Stage_4_Start()
    {
        float els = 0;
        while (els < stage_4_WaitingDuration)
        {
            els += Time.deltaTime;
            yield return null;
        }
        flagService.Reach("FLG_STAGE04_ENTERED");
        DOTweenUIUtility.UI_FadeOut(WhiteImage, whiteFadeOutDuration);
        Debug.Log("进入第四阶段");
        SaveLoadService.StageSave(4, "四阶段存档");
    }

}
