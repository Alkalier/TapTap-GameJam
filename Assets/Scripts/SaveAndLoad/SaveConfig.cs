using UnityEngine;

[CreateAssetMenu(fileName = "SaveConfig", menuName = "Game/Save Config")]
public class SaveConfig : ScriptableObject
{
    [Header("存档路径设置")]
    [SerializeField] private string saveRootPath = "Saves/";
    [SerializeField] private int maxAutoSaveCount = 5;
    
    /// <summary>
    /// 获取完整的存档根路径
    /// </summary>
    public string SaveRootPath
    {
        get
        {
            // 确保路径以斜杠结尾
            string path = saveRootPath;
            if (!path.EndsWith("/"))
                path += "/";
            
            return Application.persistentDataPath + "/" + path;
        }
    }
    
    /// <summary>
    /// 最大自动存档数量
    /// </summary>
    public int MaxAutoSaveCount => maxAutoSaveCount;
    
    /// <summary>
    /// 获取自动存档文件名
    /// </summary>
    public string GetAutoSaveFileName(int index)
    {
        return $"AutoSave_{index:D2}.save";
    }
    
    /// <summary>
    /// 获取手动存档文件名
    /// </summary>
    public string GetManualSaveFileName(string saveId)
    {
        return $"ManualSave_{saveId}.save";
    }
}