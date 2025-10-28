using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
        TaskManager.Instance.UpdateTaskTextWithClear();
        GameContext.Instance.packageIcon.SetActive(true);
        if (flagService.IsReached("FLG_STAGE01_COMPLETED")) flagService.Reach("FLG_STAGE02_ENTERED");
    }
    private void FirstTimeInRoom()
    {
        // 显示UI相关判断
        if (GameStateManager.Instance.GetCurrentGameState() < 3 && flagService.IsReached("FLG_STAGE01_BEDROOM_CALENDAR"))
        {
            GameContext.Instance.packageIcon.SetActive(true);
            GameContext.Instance.apUI.gameObject.SetActive(true);
            TaskManager.Instance.taskUI.gameObject.SetActive(true);
        }

        if (flagService.IsReached("FLG_STAGE01_ENTERED") && !flagService.IsReached("FLG_STAGE01_FIRST_BEDROOM"))
        {
            SaveLoadService.StageSave(GameStateManager.Instance.GetCurrentGameState(), "一阶段存档");

            GameContext.Instance.DiaLogManager.DisplayText(dialogs[0].name,
                 dialogs[0].text, null, true);
            GameContext.Instance.apUI.gameObject.SetActive(false);
            GameContext.Instance.packageIcon.SetActive(false);
            TaskManager.Instance.taskUI.gameObject.SetActive(false);
            flagService.Reach("FLG_STAGE01_FIRST_BEDROOM");
            EventCenter.AddListener(GameEvents.OnActionPointChanged, Puffing);
        }

        else if (flagService.IsReached("FLG_STAGE01_COMPLETED") && !flagService.IsReached("FLG_STAGE02_FIRST_BEDROOM"))
        {
            GameDataManager.SetMaxAp(10);
            GameDataManager.SetCurrentAp(10);
            SaveLoadService.StageSave(GameStateManager.Instance.GetCurrentGameState(), "二阶段存档");

            flagService.Reach("FLG_STAGE02_FIRST_BEDROOM");
            flagService.Reach("FLG_STAGE02_ENTERED");
            GameContext.Instance.DiaLogManager.DisplayText("我", "不知道为什么还是没能出去……好奇怪，这是哪？");
            GameContext.Instance.apUI.gameObject.SetActive(true);
        }

        else if (flagService.IsReached("FLG_STAGE03_COMPLETED") && !flagService.IsReached("FLG_STAGE04_FIRST_BEDROOM"))
        {
            GameContext.Instance.packageIcon.SetActive(true);
            GameContext.Instance.apUI.gameObject.SetActive(false);
            TaskManager.Instance.taskUI.gameObject.SetActive(false);
            WhiteImage.SetActive(true);
            StartCoroutine(Stage_4_Start());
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
        els = 0;
        while (els < whiteFadeOutDuration)
        {
            els += Time.deltaTime;
            yield return null;
        }
        GameContext.Instance.DiaLogManager.DisplayText(dialogs[1].name,
            dialogs[1].text, null, true);
        Debug.Log("进入第四阶段");
        SaveLoadService.StageSave(4, "四阶段存档");
        flagService.Reach("FLG_STAGE04_FIRST_BEDROOM");
    }

    public void Puffing()
    {
        if (GameDataManager.GetCurrentAp() == 3 && flagService.IsReached("FLG_STAGE01_AUTOSAVE_AP3")) 
            WwiseManager.Play(WwiseEvents.Puffing);
    }
}
