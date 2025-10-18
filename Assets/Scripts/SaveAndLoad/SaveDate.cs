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
    
    [Header("游戏数据")]
    public List<string> flagData;
    public APData apData;
    public List<PackageItemDate> packageData;
    public SceneData sceneData;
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
            packageData = new List<PackageItemDate>(),
            sceneData = new SceneData(),
            gameStateData = new GameStateData()
        };
    }
}

// 行动点数据
[System.Serializable]
public struct APData
{
    public int currentAP;
    public int maxAP;
    public bool canApBreakMax;
}

// 场景数据
[System.Serializable]
public struct SceneData
{
    public string currentSceneName;
    public List<InteractableObjectState> interactableObjects;
    
    public void SetObjectState(string objectId, string state, bool isInteracted = false)
    {
        interactableObjects ??= new List<InteractableObjectState>();
        
        var existingObject = interactableObjects.Find(obj => obj.objectId == objectId);
        if (existingObject.objectId != null)
        {
            existingObject.state = state;
            existingObject.isInteracted = isInteracted;
        }
        else
        {
            interactableObjects.Add(new InteractableObjectState 
            { 
                objectId = objectId, 
                state = state, 
                isInteracted = isInteracted 
            });
        }
    }
    
    public InteractableObjectState GetObjectState(string objectId)
    {
        return interactableObjects?.Find(obj => obj.objectId == objectId) ?? new InteractableObjectState();
    }
}

// 可交互对象状态
[System.Serializable]
public struct InteractableObjectState
{
    public string objectId;
    public string state; // 对象当前状态（如："broken", "repaired", "open", "closed"）
    public bool isInteracted; // 是否已被交互过
    public string customData; // 自定义状态数据
}

// 游戏全局状态
[System.Serializable]
public struct GameStateData
{
    public int currentDay;
    public bool isBugActive;
    public DateTime gameStartTime;
    public float totalPlayTime;
    public string currentObjective;
    
    public void AdvanceDay()
    {
        currentDay++;
        isBugActive = false; // 新的一天重置Bug状态
    }
    
    public void ActivateBug()
    {
        isBugActive = true;
    }
}