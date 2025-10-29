using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagService
{
    // 存储所有Flag的字典（通过FlagId快速查找）
    private Dictionary<string, Flag> _flags = new Dictionary<string, Flag>();
    private Dictionary<Flag, bool> _flagMap = new Dictionary<Flag, bool>();


    // 初始化：加载所有Flag资源（ScriptableObject）
    public void Initialize(List<Flag> allFlags)
    {
        _flags.Clear();
        _flagMap.Clear();
        foreach (var flag in allFlags)
        {
            if (string.IsNullOrEmpty(flag.FlagId))
            {
                Debug.LogError("Flag缺少FlagId，请检查资源配置！");
                continue;
            }
            if (_flags.ContainsKey(flag.FlagId))
            {
                Debug.LogError($"存在重复的FlagId：{flag.FlagId}，请检查资源！");
                continue;
            }
            _flags.Add(flag.FlagId, flag);
            _flagMap.Add(flag, false);
        }
    }

    // 检查Flag是否达成
    public bool IsReached(string flagId)
    {
        if (_flags.TryGetValue(flagId, out var flag))
        {
            return _flagMap[flag];
        }
        Debug.LogWarning($"未找到Flag：{flagId}");
        return false;
    }
    public bool IsReached(Flag flag)
    {
        if (_flagMap.ContainsKey(flag)) return _flagMap[flag];

        Debug.LogWarning($"未找到Flag：{flag.FlagId}");
        return false;
    }
    // 标记Flag为达成状态
    public void Reach(string flagId)
    {
        if (_flags.TryGetValue(flagId, out var flag) && !_flagMap[flag])
        {
            _flagMap[flag] = true;
            Debug.Log($"旗帜{flag}已达成");
            EventCenter.Broadcast(GameEvents.OnFlagChanged);
        }
    }

    public void Reach(Flag flag)
    {
        if (_flagMap.ContainsKey(flag))
        {
            _flagMap[flag] = true;
            EventCenter.Broadcast(GameEvents.OnFlagChanged);
            Debug.Log($"旗帜{flag.FlagId}已达成");
        }
    }
    public void DisReach(string flagId)
    {
        if (_flags.TryGetValue(flagId, out var flag))
        {
            _flagMap[flag] = false;
            Debug.Log($"旗帜{flag.FlagId}取消达成");
        }
    }
    public void DisReach(Flag flag)
    {   
        if(_flagMap.ContainsKey(flag))
        {
            _flagMap[flag] = false;
        }
        
    }
    // 存档：导出所有Flag的状态
    public List<string> SaveFlags()
    {
        var saveData = new List<string>();
        foreach (var (id, flag) in _flags)
        {
            if (_flagMap[flag]) // 只保存已达成的（默认未达成，可省略）
                saveData.Add(id);
        }
        return saveData;
    }

    // 读档：恢复Flag状态
    public void LoadFlags(List<string> saveData)
    {
        ResetAll();
        foreach (var id in saveData)
        {
            if (_flags.TryGetValue(id, out var flag))
            {
                _flagMap[flag] = true;
            }
        }
    }
    public void ResetAll()
    {
        Debug.Log("重置所有旗帜");
        foreach (var flag in _flags)
        {
            _flagMap[flag.Value] = false;
        }
    }
}