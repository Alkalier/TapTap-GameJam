using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 定义一个委托，用于行动点变化时的事件处理
public delegate void ActionPointChanged();

public static class GameDataManager
{
    private static int _currentAP = 10;
    private static int _maxAP = 10;
    private static bool _canApBreakMax = false;
    private static string _currentItemID;

    // 定义行动点变化事件
    public static event ActionPointChanged OnActionPointChanged;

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
        if (ap > _currentAP) return false;
        _currentAP -= ap;
        OnActionPointChanged?.Invoke(); // 触发行动点变化事件
        return true;
    }

    public static void IncreaseCurrentAp(int ap)
    {
        if (!_canApBreakMax) _currentAP = Mathf.Min(ap + _currentAP, _maxAP);
        else _currentAP += ap;
        OnActionPointChanged?.Invoke(); // 触发行动点变化事件
    }

    public static void IncreaseMaxAp(int ap)
    {
        _maxAP += ap;
        OnActionPointChanged?.Invoke(); // 触发行动点变化事件
    }

    public static void DecreaseMaxAp(int ap)
    {
        _maxAP = Mathf.Max(0, _maxAP - ap);
        OnActionPointChanged?.Invoke(); // 触发行动点变化事件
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
    public static void SetCurrentAp(int val)
    {
        _currentAP = val;
        OnActionPointChanged?.Invoke(); // 触发行动点变化事件
    }
    public static void SetMaxAp(int val)
    {
        _maxAP = val;
        OnActionPointChanged?.Invoke(); // 触发行动点变化事件
    }
}