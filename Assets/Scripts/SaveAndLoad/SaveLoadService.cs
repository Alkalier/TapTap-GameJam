using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using System.ComponentModel.Design.Serialization;

public static class SaveLoadService
{
    private static SaveConfig saveConfig; //存档配置文件

    private static SaveData currentSaveData; //当前存档数据
    private static string currentSaveFilePath; //当前存档路径

    public static event Action<SaveData> OnSaveLoaded;
    public static event Action<SaveData> OnGameSaved;
    public static event Action<string> OnSaveError;

    public static SaveData CurrentSaveData => currentSaveData;
    public static string CurrentSaveFilePath => currentSaveFilePath;
    public static bool HasCurrentSave => currentSaveData.saveId != null;

    public static void Initialize(SaveConfig _saveConfig)
    {
        saveConfig = _saveConfig;
        Directory.CreateDirectory(saveConfig.SaveRootPath);
    }

    #region 保存功能

    public static void StageSave(int _saveId, string reason)
    {
        string saveId = _saveId.ToString();
        ManualSave(saveId, reason);
        AutoSave(reason);
    }

    /// <summary>
    /// 手动保存
    /// </summary>
    public static void ManualSave(string saveId, string reason = "手动保存")
    {
        currentSaveData = GatherManualGameData();
        currentSaveData.saveId = saveId;
        currentSaveData.triggerReason = reason;
        currentSaveData.saveType = SaveType.ManualSave;
        if (saveConfig == null)
        {
            Debug.Log("SaveConfig没初始化");
        }
        currentSaveFilePath = saveConfig.GetManualSaveFileName(currentSaveData.saveId);
        SaveToFile(currentSaveData, currentSaveFilePath);
    }

    /// <summary>
    /// 自动保存
    /// </summary>
    public static void AutoSave(string reason = "自动保存")
    {
        currentSaveData = GatherCurrentGameData();
        currentSaveData.saveId = $"Auto_{DateTime.Now:HHmmss}";
        currentSaveData.triggerReason = reason;
        currentSaveData.saveType = SaveType.AutoSave;

        int slot = GetNextAutoSaveSlot();
        currentSaveFilePath = saveConfig.GetAutoSaveFileName(slot);
        SaveToFile(currentSaveData, currentSaveFilePath);
    }

    /// <summary>
    /// 保存到指定文件
    /// </summary>
    public static void SaveToFile(SaveData saveData, string fileName)
    {
        try
        {
            string fullPath = Path.Combine(saveConfig.SaveRootPath, fileName);
            string jsonData = JsonUtility.ToJson(saveData, true);

            File.WriteAllText(fullPath, jsonData);
            Debug.Log($"存档保存成功: {fullPath}");

            OnGameSaved?.Invoke(saveData);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"存档保存失败: {e.Message}");
            OnSaveError?.Invoke($"保存失败: {e.Message}");
        }
    }

    #endregion

    #region 加载功能

    /// <summary>
    /// 加载最新的存档
    /// </summary>
    public static bool LoadLatestSave()
    {
        var saveFiles = GetAllSaveFiles();
        if (saveFiles.Count == 0)
        {
            Debug.LogWarning("没有找到存档文件");
            return false;
        }

        // 按修改时间排序，获取最新的存档
        saveFiles.Sort((a, b) => File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));
        string latestSavePath = saveFiles[0];

        return LoadFromFile(latestSavePath);
    }

    /// <summary>
    /// 加载指定ID的手动存档
    /// </summary>
    public static bool LoadManualSave(string saveId)
    {
        string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetManualSaveFileName(saveId));
        return LoadFromFile(filePath);
    }

    public static bool LoadStageSave(int _saveId)
    {
        string saveId = _saveId.ToString();
        string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetManualSaveFileName(saveId));
        Debug.Log(filePath);
        return LoadFromFile(filePath);
    }

    /// <summary>
    /// 加载自动存档槽位
    /// </summary>
    public static bool LoadAutoSave(int slot = 0)
    {
        string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetAutoSaveFileName(slot));
        return LoadFromFile(filePath);
    }

    /// <summary>
    /// 从文件加载存档
    /// </summary>
    public static bool LoadFromFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"存档文件不存在: {filePath}");
                return false;
            }

            string jsonData = File.ReadAllText(filePath);
            currentSaveData = JsonUtility.FromJson<SaveData>(jsonData);
            currentSaveFilePath = filePath;

            Debug.Log($"存档加载成功: {filePath}");

            // 应用存档数据到游戏
            ApplySaveDataToGame(currentSaveData);

            OnSaveLoaded?.Invoke(currentSaveData);
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"存档加载失败: {e.Message}");
            OnSaveError?.Invoke($"加载失败: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// 获取所有存档文件
    /// </summary>
    public static List<string> GetAllSaveFiles()
    {
        List<string> saveFiles = new List<string>();

        try
        {
            if (Directory.Exists(saveConfig.SaveRootPath))
            {
                string[] files = Directory.GetFiles(saveConfig.SaveRootPath, "*.save");
                saveFiles.AddRange(files);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"获取存档文件列表失败: {e.Message}");
        }

        return saveFiles;
    }

    public static SaveData GetAutoSaveInfo(int _saveId)
    {
        string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetAutoSaveFileName(_saveId));
        return GetSaveInfo(filePath);
    }

    /// <summary>
    /// 获取存档信息（不加载完整数据）
    /// </summary>
    public static SaveData GetSaveInfo(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return new SaveData();

            string jsonData = File.ReadAllText(filePath);
            return JsonUtility.FromJson<SaveData>(jsonData);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"获取存档信息失败: {e.Message}");
            return new SaveData();
        }
    }

    #endregion

    #region 删除功能

    /// <summary>
    /// 删除指定存档
    /// </summary>
    public static bool DeleteSave(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log($"存档删除成功: {filePath}");
                return true;
            }
            return false;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"存档删除失败: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// 删除指定自动存档
    /// </summary>
    public static void DeleteAutoSave(int _saveId)
    {
        string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetAutoSaveFileName(_saveId));
        DeleteSave(filePath);
    }

    /// <summary>
    /// 删除所有自动存档
    /// </summary>
    public static void DeleteAllAutoSaves()
    {
        for (int i = 0; i < saveConfig.MaxAutoSaveCount; i++)
        {
            string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetAutoSaveFileName(i));
            DeleteSave(filePath);
        }
    }

    #endregion

    #region 工具方法

    public static int GetMaxAutoSaveCount()
    {
        return saveConfig.MaxAutoSaveCount;
    }

    /// <summary>
    /// 获取下一个自动存档槽位
    /// </summary>
    private static int GetNextAutoSaveSlot()
    {
        int oldestSlot = 0;
        DateTime oldestTime = DateTime.MaxValue;
        for (int i = 0; i < saveConfig.MaxAutoSaveCount; i++)
        {
            string filePath = Path.Combine(saveConfig.SaveRootPath, saveConfig.GetAutoSaveFileName(i));
            if (!File.Exists(filePath))
                return i;
            else
            {
                DateTime lastWriteTime = File.GetLastWriteTime(filePath);
                if (lastWriteTime < oldestTime)
                {
                    oldestTime = lastWriteTime;
                    oldestSlot = i;
                }
            }
        }

        // 如果所有槽位都有存档，覆盖最旧的一个
        return oldestSlot;
    }

    /// <summary>
    /// 从游戏各个系统收集当前数据
    /// </summary>
    private static SaveData GatherCurrentGameData()
    {
        return new SaveData
        {
            saveTime = DateTime.Now,
            gameStateData = GatherGameStateData(),
            packageData = GatherBackpackData(),
            flagData = GatherFlagData(),
            apData = GatherAPData()
        };
    }

    private static SaveData GatherManualGameData()
    {
        return new SaveData
        {
            saveTime = DateTime.Now,
            gameStateData = GatherManualGameStateData(),
            packageData = GatherBackpackData(),
            flagData = GatherFlagData(),
            apData = GatherManualAPData()
        };
    }

    /// <summary>
    /// 应用存档数据到游戏
    /// </summary>
    private static void ApplySaveDataToGame(SaveData saveData)
    {
        // 这里实现将存档数据应用到游戏中的逻辑
        Debug.Log($"应用存档数据: {saveData.saveId}");

        // 示例：恢复游戏状态
        ApplyGameStateData(saveData.gameStateData);

        // 示例：恢复背包
        ApplyBackpackData(saveData.packageData);

        // 示例：恢复旗帜状态
        ApplyFlagData(saveData.flagData);

        // 示例：恢复行动点
        ApplyAPData(saveData.apData);
        SceneController.instance.LoadSceneWithLoading(saveData.gameStateData.roomName);
    }

    #endregion

    #region 数据收集方法

    private static GameStateData GatherGameStateData()
    {
        int _currentGameStage = GameStateManager.Instance.GetCurrentGameState();
        string _roomName = SceneController.instance.GatherCurrentSceneName();

        if (_roomName == "SpecialSceneGroup")
        {
            string _SpecialCameraName = SpecialCameraManager.instance.GetCurrentActiveCameraName();

            return new GameStateData
            {
                currentGameStage = _currentGameStage,
                roomName = _roomName,
                SpecialCameraName = _SpecialCameraName
            };
        }
        else
        {
            return new GameStateData
            {
                currentGameStage = _currentGameStage,
                roomName = _roomName,
                SpecialCameraName = null
            };
        }
    }

    private static GameStateData GatherManualGameStateData()
    {
        int _currentGameStage = GameStateManager.Instance.GetCurrentGameState();
        string _roomName;
        switch (_currentGameStage)
        {
            case 3:
                _roomName = "Stage3";
                break;
            default:
                _roomName = "Monian's Room";
                break;
        }

        return new GameStateData
            {
                currentGameStage = _currentGameStage,
                roomName = _roomName,
                SpecialCameraName = null
            };
    }

    private static List<PackageItemData> GatherBackpackData()
    {
        // 从背包系统获取数据
        var backpack = GameContext.Instance.PackageService.SavePackage();
        return backpack;
    }

    private static List<string> GatherFlagData()
    {
        // 从旗帜系统获取数据
        var flagData = GameContext.Instance.FlagService.SaveFlags();
        return flagData;
    }

    private static APData GatherManualAPData()
    {
        return new APData
        {
            currentAP = GameDataManager.GetMaxAp(),
            maxAP = GameDataManager.GetMaxAp(),
            canApBreakMax = GameDataManager.GetCanApBreakMax()
        };
    }

    private static APData GatherAPData()
    {
        return new APData
        {
            currentAP = GameDataManager.GetCurrentAp(),
            maxAP = GameDataManager.GetMaxAp(),
            canApBreakMax = GameDataManager.GetCanApBreakMax()
        };
    }

    #endregion

    #region 数据应用方法

    private static void ApplyGameStateData(GameStateData data)
    {
        GameStateManager.Instance.SetCurrentGameState(data.currentGameStage);
        if (data.roomName == "SpecialSceneGroup")  GameDataManager.SetSpecialCameraName(data.SpecialCameraName);
    }

    private static void ApplyBackpackData(List<PackageItemData> data)
    {
        // 应用到背包系统
        GameContext.Instance.PackageService.LoadPackage(data);
        Debug.Log($"恢复背包: {data.Count}个物品");
    }

    private static void ApplyFlagData(List<string> data)
    {
        // 应用到旗帜系统
        GameContext.Instance.FlagService.LoadFlags(data);
    }

    private static void ApplyAPData(APData data)
    {
        // 应用到行动点系统
        GameDataManager.SetApBreakMax(data.canApBreakMax);
        GameDataManager.SetCurrentAp(data.currentAP);
        GameDataManager.SetMaxAp(data.maxAP);
        Debug.Log($"恢复行动点: {data.currentAP}/{data.maxAP}");
    }

    #endregion
}