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
    public FlagData flagData;
    public APData apData;
    public BackpackData backpackData;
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
            flagData = new FlagData(),
            apData = new APData(),
            backpackData = new BackpackData(),
            sceneData = new SceneData(),
            gameStateData = new GameStateData()
        };
    }
}

// 旗帜数据
[System.Serializable]
public struct FlagData
{
    public List<string> triggeredFlags;
    public Dictionary<string, bool> flagStates;
    public Dictionary<string, int> flagCounters;
    
    public void SetFlag(string flagName, bool state)
    {
        flagStates ??= new Dictionary<string, bool>();
        flagStates[flagName] = state;
        
        if (state && !triggeredFlags.Contains(flagName))
        {
            triggeredFlags ??= new List<string>();
            triggeredFlags.Add(flagName);
        }
    }
    
    public bool GetFlag(string flagName)
    {
        return flagStates != null && flagStates.ContainsKey(flagName) && flagStates[flagName];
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

// 背包数据
[System.Serializable]
public struct BackpackData
{
    public List<BackpackItem> items;
    public int maxCapacity;
    public int currency;
    
    public bool AddItem(string itemId, int quantity = 1)
    {
        items ??= new List<BackpackItem>();
        
        var existingItem = items.Find(item => item.itemId == itemId);
        if (existingItem.itemId != null)
        {
            existingItem.quantity += quantity;
            return true;
        }
        else if (items.Count < maxCapacity)
        {
            items.Add(new BackpackItem { itemId = itemId, quantity = quantity });
            return true;
        }
        
        return false;
    }
    
    public bool RemoveItem(string itemId, int quantity = 1)
    {
        var existingItem = items.Find(item => item.itemId == itemId);
        if (existingItem.itemId != null && existingItem.quantity >= quantity)
        {
            existingItem.quantity -= quantity;
            if (existingItem.quantity <= 0)
            {
                items.Remove(existingItem);
            }
            return true;
        }
        return false;
    }
}

// 物品结构
[System.Serializable]
public struct BackpackItem
{
    public string itemId;
    public int quantity;
    public string customData; // 用于存储额外的物品数据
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