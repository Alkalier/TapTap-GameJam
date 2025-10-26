using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SaveData
{
    [Header("基础信息")]
    public string saveId;
    public DateTime saveTime;
    public string triggerReason;
    public SaveType saveType;

    [Header("游戏数据")]
    public List<string> flagData;
    public APData apData;
    public List<PackageItemData> packageData;
    public GameStateData gameStateData;

    /// <summary>
    /// 创建新的存档数据
    /// </summary>
    public static SaveData CreateNew(string id, string reason = "手动保存")
    {
        return new SaveData
        {
            saveId = id,
            saveTime = DateTime.Now,
            triggerReason = reason,
            flagData = new List<string>(),
            apData = new APData(),
            packageData = new List<PackageItemData>(),
            gameStateData = new GameStateData()
        };
    }
}

public enum SaveType
{
    ManualSave,
    AutoSave
}

// 行动点数据
[System.Serializable]
public struct APData
{
    public int currentAP;
    public int maxAP;
    public bool canApBreakMax;
}

// 游戏全局状态
[System.Serializable]
public struct GameStateData
{
    public string roomName;
    public int currentGameStage;
    public string SpecialCameraName;
}