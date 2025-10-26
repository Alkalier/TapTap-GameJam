using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.MPE;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    private int _currentGameState = 1;
    private FlagService flagService;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    {
        flagService = GameContext.Instance.FlagService;
    }
    private void OnEnable()
    {
        EventCenter.AddListener(GameEvents.OnActionPointChanged, StateChange);
        EventCenter.AddListener(GameEvents.OnActionPointChanged, StateSave1);
    }

    private void OnDisable()
    {
        EventCenter.RemoveListener(GameEvents.OnActionPointChanged, StateChange);
        EventCenter.RemoveListener(GameEvents.OnActionPointChanged, StateSave1);

    }
    
    public int GetCurrentGameState()
    {
        return _currentGameState;
    }
    public void SetCurrentGameState(int gameState)
    {
        _currentGameState = gameState; 
    }

    private void StateSave1()
    {
        if (_currentGameState != 1 || flagService.IsReached("FLG_STAGE01_AUTOSAVE_AP3") || GameDataManager.GetCurrentAp() != 3) return;
        //TODO: 播放小离事件
        SaveLoadService.AutoSave("朋友请喝茶");
        flagService.Reach("FLG_STAGE01_AUTOSAVE_AP3");
    }
    private void ReloadState()
    {
        if (GameDataManager.GetCurrentAp() != 0) return;

        SaveLoadService.LoadStageSave(_currentGameState);
        WwiseManager.StopAll();
        GameDataManager.SetCurrentAp(GameDataManager.GetMaxAp());
        Debug.Log($"当前阶段{_currentGameState}");
        if (_currentGameState == 1 || _currentGameState == 2 || _currentGameState == 4)
        {
            SceneController.instance.LoadSceneWithLoading("Monian's Room");
        }

    }
    private void StateChange()
    {
        //TODO:每次切换阶段完成后 记得将对应的FLG_STAGE0X_ENTERED给Reach一下
        switch(_currentGameState)
        {
            case 1:
                if (flagService.IsReached("FLG_STAGE01_PAPERS_COMBINED")
                    && flagService.IsReached("FLG_STAGE01_STUDY_BLUEPRINT")
                    && flagService.IsReached("FLG_STAGE01_FOYER_BANANA_ATTEMPT"))
                {
                    flagService.Reach("FLG_STAGE01_COMPLETED");
                    if (GameDataManager.GetCurrentAp() == 0)
                    {
                        _currentGameState++;
                        //TODO:切换第二阶段
                        GameDataManager.SetMaxAp(10);
                        SaveLoadService.StageSave(_currentGameState, "二阶段存档");
                        TaskManager.Instance.UpdateTaskTextWithClear();
                    }
                }
                ReloadState();
                break;
            case 2:
            //TODO:补全切换阶段条件
                if (flagService.IsReached("FLG_STAGE02_RADIO_BROADCAST_SECOND")
                    && flagService.IsReached("FLG_STAGE02_STUDY_PHOTO_REVIEW")
                    && flagService.IsReached("FLG_STAGE02_AO_RECORD_RETRIEVED"))
                {
                    flagService.Reach("FLG_STAGE02_REQUIRED_SET_COMPLETE");
                    TaskManager.Instance.UpdateTaskTextWithClear();
                    SceneController.instance.LoadSceneWithLoading("SpecialTalkingScene");
                }
                else ReloadState();
                break;
            case 3:
                if(flagService.IsReached("FLG_STAGE03_PHOTO_ACQUIRED"))
                {
                    flagService.Reach("FLG_STAGE03_COMPLETED");
                    if (GameDataManager.GetCurrentAp() == 0)
                    {
                        _currentGameState++;
                        //TODO:切换第四阶段逻辑 回到房间中 部分UI崩坏等
                        TaskManager.Instance.UpdateTaskTextWithClear();
                        SaveLoadService.StageSave(_currentGameState, "四阶段存档");
                    }
                }
                else ReloadState();
                break;
            case 4:
                if (flagService.IsReached("FLG_STAGE04_ENDING_SPECIAL") || flagService.IsReached("FLG_STAGE04_LOOP_TO_STAGE01"))
                {
                    flagService.Reach("FLG_STAGE04_COMPLETED");
                    if (flagService.IsReached("FLG_STAGE04_ENDING_SPECIAL"))
                    {
                        //TODO:特殊结局操作
                        return;
                    }
                    //TODO:普通结局操作
                }
                ReloadState();
                break;
        }

    }

    private void UpdateStateSave1()
    {
        if (flagService.IsReached("FLG_STAGE01_AP_CLEAR")) return;

        SaveLoadService.StageSave(1, "一阶段存档");

        flagService.Reach("FLG_STAGE01_AP_CLEAR");
        
        SaveLoadService.LoadStageSave(1);
    }


    private GameStateManager()
    {

    }
}