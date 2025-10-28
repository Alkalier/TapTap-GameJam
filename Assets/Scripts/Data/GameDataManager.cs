using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public static class GameDataManager
{
    private static int _currentAP = 12;
    private static int _maxAP = 12;
    private static bool _canApBreakMax = false;
    private static string _currentItemID;
    private static int _currentGameStage = 0;
    private static string _specialCameraName;
    private static int _currentConsumeAp;
    public static float musicVolume = 100f;
    public static float sfxVolume = 100f;
    public static float allVolume = 100f;
    public static bool isMusic = false;


    //TODO:存储_isVaseInPackage，_vaseState
    private static bool _isVaseInPackage = false;
    private static int _vaseState = 1;
    public static void SetMusicvolume(float volume)
    {
        musicVolume = volume;
        WwiseManager.SetVolume(WwiseSoundSwitch.MusicVolume, volume);
    }

    public static void SetSfxvolume(float volume)
    {
        sfxVolume = volume;
        WwiseManager.SetVolume(WwiseSoundSwitch.SFXVolume, volume);
    }

    public static void SetAllvolume(float volume)
    {
        allVolume = volume;
        WwiseManager.SetVolume(WwiseSoundSwitch.TotalVolume, volume);
    }
    public static void Puffing()
    {
        if (_currentAP == 3) WwiseManager.PlaySfxOnly(WwiseEvents.Puffing);
    }
    public static int GetVaseState()
    {
        return _vaseState;
    }
    public static bool IsVaseInPackage()
    {
        return _isVaseInPackage;
    }
    public static void SetVaseInPackage(bool isVaseInPackage)
    {
        if(!isVaseInPackage)
        {
            _vaseState = _vaseState + 1 > 5 ? 1 : _vaseState + 1;
            switch (_vaseState)
            {
                case 2:
                    GameContext.Instance.FlagService.Reach("FLG_STAGE02_VASE_STEP_01");
                    break;
                case 3:
                    GameContext.Instance.FlagService.Reach("FLG_STAGE02_VASE_STEP_02");
                    break;
                case 4:
                    GameContext.Instance.FlagService.Reach("FLG_STAGE02_VASE_STEP_03");
                    break;
            }
        }
        _isVaseInPackage = isVaseInPackage;
    }
    public static int GetCurrentConsumeAp()
    {
        int ConsumeAp = _currentConsumeAp;
        _currentConsumeAp = 0;
        return ConsumeAp;
    }
    public static void SetCurrentConsumeAp(int currentConsumeAp)
    {
        _currentConsumeAp = currentConsumeAp;
    }

    public static string GetSpecialCameraName()
    {
        return _specialCameraName;
    }

    public static int GetCurrentGameStage()
    {
        return _currentGameStage;
    }

    public static int GetCurrentAp()
    {
        return _currentAP;
    }

    public static int GetMaxAp()
    {
        return _maxAP;
    }

    public static bool GetCanApBreakMax()
    {
        return _canApBreakMax;
    }


    public static bool DecreaseCurrentAp(int ap)
    {
        if (GameStateManager.Instance.GetCurrentGameState() > 2) return false;
        if (ap > _currentAP && GameStateManager.Instance.GetCurrentGameState() != 2) return false;
        if (GameStateManager.Instance.GetCurrentGameState() == 2) _currentAP += ap;
        else _currentAP -= ap;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
        
        return true;
    }

    public static void IncreaseCurrentAp(int ap)
    {
        if (GameStateManager.Instance.GetCurrentGameState() > 2) return;
        if (!_canApBreakMax) _currentAP = Mathf.Min(ap + _currentAP, _maxAP);
        else _currentAP += ap;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }

    public static void IncreaseMaxAp(int ap)
    {
        _maxAP += ap;
    }

    public static void DecreaseMaxAp(int ap)
    {
        _maxAP = Mathf.Max(0, _maxAP - ap);
    }

    public static void SetCurrentItemID(string useItemID)
    {
        _currentItemID = useItemID;
    }

    public static string GetCurrentItemID()
    {
        return _currentItemID;
    }

    public static void ResetCurrentItemID()
    {
        _currentItemID = "";
    }

    public static void SetApBreakMax(bool canApBreakMax) => _canApBreakMax = canApBreakMax;
    public static void SetSpecialCameraName(string specialCameraName) => _specialCameraName = specialCameraName;

    public static void SetCurrentGameStage(int val)
    {
        _currentGameStage = val;
    }
    public static void SetCurrentAp(int val)
    {
        _currentAP = val;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }
    public static void SetMaxAp(int val)
    {
        _maxAP = val;
    }
}