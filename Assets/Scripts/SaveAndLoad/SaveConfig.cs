using UnityEngine;
using System;
using System.Collections.Generic;

// 存档配置表
[CreateAssetMenu(fileName = "SaveConfig", menuName = "Game/Save Configuration")]
public class SaveConfig : ScriptableObject
{
    [Header("基础设置")]
    [SerializeField] private string saveRootPath = "Saves/";
    [SerializeField] private int maxAutoSaveCount = 5;
    [SerializeField] private bool enableEncryption = true;
    [SerializeField] private List<SaveData> saveDateList = new List<SaveData>();
    
    [Header("加密设置")]
    [SerializeField] private string encryptionKey = "YourEncryptionKey123";
    
    // 属性访问器
    public string SaveRootPath 
    { 
        get 
        { 
            return System.IO.Path.Combine(Application.persistentDataPath, saveRootPath);
        } 
    }
    
    public int MaxAutoSaveCount => maxAutoSaveCount;
    public bool EnableEncryption => enableEncryption;
    public string EncryptionKey => encryptionKey;
    
    /// <summary>
    /// 获取自动存档文件名
    /// </summary>
    /// <param name="index">存档索引</param>
    /// <returns>完整的存档文件路径</returns>
    public string GetAutoSavePath(int index)
    {
        return System.IO.Path.Combine(SaveRootPath, $"AutoSave_{index:D2}.save");
    }
    
    /// <summary>
    /// 获取手动存档文件名
    /// </summary>
    /// <param name="slot">存档槽位</param>
    /// <returns>完整的存档文件路径</returns>
    public string GetManualSavePath(int slot)
    {
        return System.IO.Path.Combine(SaveRootPath, $"ManualSave_{slot:D2}.save");
    }
    
    /// <summary>
    /// 简单的XOR加密/解密
    /// </summary>
    /// <param name="data">要加密/解密的数据</param>
    /// <returns>处理后的数据</returns>
    public byte[] XOREncryptDecrypt(byte[] data)
    {
        if (!enableEncryption || data == null)
            return data;
            
        byte[] keyBytes = System.Text.Encoding.UTF8.GetBytes(encryptionKey);
        byte[] result = new byte[data.Length];
        
        for (int i = 0; i < data.Length; i++)
        {
            result[i] = (byte)(data[i] ^ keyBytes[i % keyBytes.Length]);
        }
        
        return result;
    }
    
    /// <summary>
    /// 确保存档目录存在
    /// </summary>
    public void EnsureSaveDirectoryExists()
    {
        if (!System.IO.Directory.Exists(SaveRootPath))
        {
            System.IO.Directory.CreateDirectory(SaveRootPath);
        }
    }
    
    /// <summary>
    /// 获取下一个自动存档索引（循环覆盖）
    /// </summary>
    /// <param name="currentIndex">当前索引</param>
    /// <returns>下一个存档索引</returns>
    public int GetNextAutoSaveIndex(int currentIndex)
    {
        return (currentIndex + 1) % maxAutoSaveCount;
    }
    
    /// <summary>
    /// 清理过期的自动存档（保留最新的maxAutoSaveCount个）
    /// </summary>
    public void CleanupOldAutoSaves()
    {
        try
        {
            EnsureSaveDirectoryExists();
            var directory = new System.IO.DirectoryInfo(SaveRootPath);
            var autoSaveFiles = directory.GetFiles("AutoSave_*.save");
            
            if (autoSaveFiles.Length > maxAutoSaveCount)
            {
                // 按最后修改时间排序，删除最旧的文件
                Array.Sort(autoSaveFiles, (a, b) => b.LastWriteTime.CompareTo(a.LastWriteTime));
                
                for (int i = maxAutoSaveCount; i < autoSaveFiles.Length; i++)
                {
                    autoSaveFiles[i].Delete();
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"清理自动存档时出错: {ex.Message}");
        }
    }
}