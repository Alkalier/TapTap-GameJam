using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public static class GameDataManager
{
    private static int _currentAP = 10;
    private static int _maxAP = 10;
    private static bool _canApBreakMax = false;
    private static string _currentItemID;
    private static int _currentGameStage = 0;
    private static string _specialCameraName;

    public static string GetSpecialCameraName()
    {
        return _specialCameraName;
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

    public static int GetCurrentGameStage()
    {
        return _currentGameStage;
    }

    public static bool DecreaseCurrentAp(int ap)
    {
        if (ap > _currentAP) return false;
        _currentAP -= ap;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
        
        return true;
    }

    public static void IncreaseCurrentAp(int ap)
    {
        if (!_canApBreakMax) _currentAP = Mathf.Min(ap + _currentAP, _maxAP);
        else _currentAP += ap;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }

    public static void IncreaseMaxAp(int ap)
    {
        _maxAP += ap;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }

    public static void DecreaseMaxAp(int ap)
    {
        _maxAP = Mathf.Max(0, _maxAP - ap);
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }

    public static void SetCurrentItemID(string useItemID)
    {
        _currentItemID = useItemID;
    }

    public static void SetCurrentGameStage(int _targetStage)
    {
        _currentGameStage = _targetStage;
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
    public static void SetCurrentAp(int val)
    {
        _currentAP = val;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }
    public static void SetMaxAp(int val)
    {
        _maxAP = val;
        EventCenter.Broadcast(GameEvents.OnActionPointChanged);
    }
}