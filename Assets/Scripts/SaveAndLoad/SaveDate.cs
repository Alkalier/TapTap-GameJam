using UnityEngine;
using System;
using System.Collections.Generic;

// 旗帜数据 - 用于记录游戏中的各种状态标记
[System.Serializable]
public struct FlagData
{
    [SerializeField] private List<string> setFlags;          // 已设置的旗帜
    [SerializeField] private Dictionary<string, int> flagValues; // 旗帜数值
    
    public IReadOnlyList<string> SetFlags => setFlags ?? (setFlags = new List<string>());
    public IReadOnlyDictionary<string, int> FlagValues => flagValues ?? (flagValues = new Dictionary<string, int>());
    
    /// <summary>
    /// 设置旗帜状态
    /// </summary>
    public void SetFlag(string flagName, bool isSet = true)
    {
        if (setFlags == null)
            setFlags = new List<string>();
            
        if (isSet)
        {
            if (!setFlags.Contains(flagName))
                setFlags.Add(flagName);
        }
        else
        {
            setFlags.Remove(flagName);
        }
    }
    
    /// <summary>
    /// 检查旗帜是否设置
    /// </summary>
    public bool HasFlag(string flagName)
    {
        return setFlags != null && setFlags.Contains(flagName);
    }
    
    /// <summary>
    /// 设置旗帜数值
    /// </summary>
    public void SetFlagValue(string flagName, int value)
    {
        if (flagValues == null)
            flagValues = new Dictionary<string, int>();
            
        flagValues[flagName] = value;
    }
    
    /// <summary>
    /// 获取旗帜数值
    /// </summary>
    public int GetFlagValue(string flagName, int defaultValue = 0)
    {
        if (flagValues != null && flagValues.ContainsKey(flagName))
            return flagValues[flagName];
        return defaultValue;
    }
    
    /// <summary>
    /// 清除所有旗帜数据
    /// </summary>
    public void Clear()
    {
        setFlags?.Clear();
        flagValues?.Clear();
    }
}

// 行动点数据
[System.Serializable]
public struct APData
{
    [SerializeField] private int currentAP;      // 当前AP
    [SerializeField] private int maxAP;          // 最大AP
    [SerializeField] private int totalConsumedAP; // 总消耗AP
    [SerializeField] private int dayStartAP;     // 每日开始时的AP
    
    public int CurrentAP 
    { 
        get => currentAP; 
        set => currentAP = Mathf.Clamp(value, 0, maxAP); 
    }
    
    public int MaxAP 
    { 
        get => maxAP; 
        set 
        { 
            maxAP = Mathf.Max(0, value);
            currentAP = Mathf.Clamp(currentAP, 0, maxAP);
        } 
    }
    
    public int TotalConsumedAP => totalConsumedAP;
    public int DayStartAP => dayStartAP;
    
    /// <summary>
    /// 消耗AP
    /// </summary>
    public bool ConsumeAP(int amount)
    {
        if (currentAP >= amount)
        {
            currentAP -= amount;
            totalConsumedAP += amount;
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 恢复AP
    /// </summary>
    public void RestoreAP(int amount)
    {
        currentAP = Mathf.Min(currentAP + amount, maxAP);
    }
    
    /// <summary>
    /// 设置每日开始AP
    /// </summary>
    public void SetDayStartAP(int ap)
    {
        dayStartAP = ap;
        currentAP = ap;
    }
    
    /// <summary>
    /// 重置为每日开始状态
    /// </summary>
    public void ResetToDayStart()
    {
        currentAP = dayStartAP;
    }
}

// 场景对象状态
[System.Serializable]
public struct SceneObjectState
{
    public string objectId;          // 对象唯一ID
    public bool isActive;            // 是否激活
    public bool isInteracted;        // 是否已交互过
    public string stateData;         // 状态数据（JSON格式）
    public Vector3 position;         // 位置
    public Vector3 rotation;         // 旋转
    
    public SceneObjectState(string id)
    {
        objectId = id;
        isActive = true;
        isInteracted = false;
        stateData = "";
        position = Vector3.zero;
        rotation = Vector3.zero;
    }
}

// 场景数据
[System.Serializable]
public struct SceneData
{
    [SerializeField] private string currentSceneName;                    // 当前场景名称
    [SerializeField] private List<SceneObjectState> objectStates;       // 场景对象状态
    [SerializeField] private Vector3 playerPosition;                    // 玩家位置
    [SerializeField] private Vector3 playerRotation;                    // 玩家旋转
    
    public string CurrentSceneName 
    { 
        get => currentSceneName; 
        set => currentSceneName = value; 
    }
    
    public Vector3 PlayerPosition 
    { 
        get => playerPosition; 
        set => playerPosition = value; 
    }
    
    public Vector3 PlayerRotation 
    { 
        get => playerRotation; 
        set => playerRotation = value; 
    }
    
    public IReadOnlyList<SceneObjectState> ObjectStates => objectStates ?? (objectStates = new List<SceneObjectState>());
    
    /// <summary>
    /// 设置场景对象状态
    /// </summary>
    public void SetObjectState(SceneObjectState state)
    {
        if (objectStates == null)
            objectStates = new List<SceneObjectState>();
            
        // 查找并更新现有状态，或添加新状态
        for (int i = 0; i < objectStates.Count; i++)
        {
            if (objectStates[i].objectId == state.objectId)
            {
                objectStates[i] = state;
                return;
            }
        }
        
        objectStates.Add(state);
    }
    
    /// <summary>
    /// 获取场景对象状态
    /// </summary>
    public SceneObjectState? GetObjectState(string objectId)
    {
        if (objectStates == null) return null;
        
        foreach (var state in objectStates)
        {
            if (state.objectId == objectId)
                return state;
        }
        return null;
    }
    
    /// <summary>
    /// 移除场景对象状态
    /// </summary>
    public void RemoveObjectState(string objectId)
    {
        if (objectStates == null) return;
        
        for (int i = 0; i < objectStates.Count; i++)
        {
            if (objectStates[i].objectId == objectId)
            {
                objectStates.RemoveAt(i);
                return;
            }
        }
    }
    
    /// <summary>
    /// 设置玩家位置和旋转
    /// </summary>
    public void SetPlayerTransform(Vector3 position, Vector3 rotation)
    {
        playerPosition = position;
        playerRotation = rotation;
    }
}

// 游戏全局状态数据
[System.Serializable]
public struct GameStateData
{
    [SerializeField] private int currentDay;                    // 当前天数
    [SerializeField] private bool isBugActive;                 // Bug是否生效中
    [SerializeField] private float gameTime;                   // 游戏时间（秒）
    [SerializeField] private string currentObjective;          // 当前目标
    [SerializeField] private List<string> completedObjectives; // 已完成目标
    
    public int CurrentDay 
    { 
        get => currentDay; 
        set => currentDay = Mathf.Max(1, value); 
    }
    
    public bool IsBugActive 
    { 
        get => isBugActive; 
        set => isBugActive = value; 
    }
    
    public float GameTime 
    { 
        get => gameTime; 
        set => gameTime = Mathf.Max(0, value); 
    }
    
    public string CurrentObjective 
    { 
        get => currentObjective; 
        set => currentObjective = value; 
    }
    
    public IReadOnlyList<string> CompletedObjectives => completedObjectives ?? (completedObjectives = new List<string>());
    
    /// <summary>
    /// 进入新的一天
    /// </summary>
    public void AdvanceToNextDay()
    {
        currentDay++;
        gameTime = 0;
        isBugActive = false;
    }
    
    /// <summary>
    /// 添加游戏时间
    /// </summary>
    public void AddGameTime(float seconds)
    {
        gameTime += seconds;
    }
    
    /// <summary>
    /// 设置当前目标
    /// </summary>
    public void SetObjective(string objectiveId)
    {
        currentObjective = objectiveId;
    }
    
    /// <summary>
    /// 完成当前目标
    /// </summary>
    public void CompleteCurrentObjective()
    {
        if (!string.IsNullOrEmpty(currentObjective))
        {
            if (completedObjectives == null)
                completedObjectives = new List<string>();
                
            if (!completedObjectives.Contains(currentObjective))
                completedObjectives.Add(currentObjective);
                
            currentObjective = "";
        }
    }
    
    /// <summary>
    /// 检查目标是否已完成
    /// </summary>
    public bool IsObjectiveCompleted(string objectiveId)
    {
        return completedObjectives != null && completedObjectives.Contains(objectiveId);
    }
    
    /// <summary>
    /// 激活/禁用Bug状态
    /// </summary>
    public void SetBugActive(bool active)
    {
        isBugActive = active;
    }
}

// 主存档数据结构
[System.Serializable]
public struct SaveData
{
    // 基础信息
    public string saveId;                   // 存档唯一ID
    public DateTime saveTime;               // 存档时间
    public string triggerReason;            // 触发原因（自动/手动/特定事件）
    public string saveName;                 // 存档显示名称
    public Texture2D screenshot;            // 存档截图
    
    // 游戏数据
    public FlagData flagData;               // 旗帜数据
    public APData apData;                   // 行动点数据
    // public BackpackData backpackData;       // 背包数据
    public SceneData sceneData;             // 场景数据
    public GameStateData gameStateData;     // 游戏全局状态数据
    
    // 元数据
    public string gameVersion;              // 游戏版本
    public int playTimeSeconds;             // 游玩时间（秒）
    
    /// <summary>
    /// 创建新存档数据
    /// </summary>
    public static SaveData CreateNew(string triggerReason = "Manual", string customName = "")
    {
        return new SaveData
        {
            saveId = Guid.NewGuid().ToString(),
            saveTime = DateTime.Now,
            triggerReason = triggerReason,
            saveName = string.IsNullOrEmpty(customName) ? $"存档_{DateTime.Now:yyyyMMdd_HHmmss}" : customName,
            gameVersion = Application.version,
            flagData = new FlagData(),
            apData = new APData(),
            // backpackData = new BackpackData(),
            sceneData = new SceneData(),
            gameStateData = new GameStateData()
        };
    }
    
    /// <summary>
    /// 创建自动存档数据
    /// </summary>
    public static SaveData CreateAutoSave(string triggerReason)
    {
        var saveData = CreateNew(triggerReason, $"自动存档_{DateTime.Now:HHmmss}");
        return saveData;
    }
    
    /// <summary>
    /// 验证存档数据完整性
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrEmpty(saveId) && 
               !string.IsNullOrEmpty(gameVersion) &&
               saveTime > DateTime.MinValue;
    }
    
    /// <summary>
    /// 获取存档显示信息
    /// </summary>
    public string GetDisplayInfo()
    {
        return $"存档: {saveName}\n" +
               $"时间: {saveTime:yyyy-MM-dd HH:mm}\n" +
               $"天数: {gameStateData.CurrentDay}\n" +
               $"场景: {sceneData.CurrentSceneName}\n" +
               $"AP: {apData.CurrentAP}/{apData.MaxAP}";
    }
    
    /// <summary>
    /// 设置存档截图
    /// </summary>
    public void SetScreenshot(Texture2D screenshotTexture)
    {
        screenshot = screenshotTexture;
    }
    
    /// <summary>
    /// 清除存档截图释放内存
    /// </summary>
    public void ClearScreenshot()
    {
        if (screenshot != null)
        {
            UnityEngine.Object.Destroy(screenshot);
            screenshot = null;
        }
    }
}