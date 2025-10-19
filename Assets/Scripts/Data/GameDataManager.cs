using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameDataManager
{

    private static int _currentAP = 100;                     //当前AP
    private static int _maxAP = 100;                         //最大AP
    private static bool _canApBreakMax = false;             //AP是否可以超过最大值
    private static string _currentItemID;                   //当前使用的物品ID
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
        return true;
    }

    public static void IncreaseCurrentAp(int ap)
    {
        if (!_canApBreakMax) _currentAP = Mathf.Min(ap + _currentAP, _maxAP);
        else _currentAP += ap;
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
    public static void SetCurrentAp(int val) => _currentAP = val;
    public static void SetMaxAp(int val) => _maxAP = val;

}
