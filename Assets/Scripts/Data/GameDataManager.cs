using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    private string dataPath;

    private PlayerData playerData;
    private GameConfig gameConfig;
    private SaveData saveData;

    private void Awake()
    {
        if(Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitData();
        }
        else 
        {
            Destroy(gameObject);
        }
    }
    
    // 优先加载本地数据
    private void InitData() 
    {
        dataPath = Path.Combine(Application.persistentDataPath, "gamedata.json");

        if (File.Exists(dataPath))
        {
            try 
            {
                string json = File.ReadAllText(dataPath);
                DataWrapper wrapper = JsonUtility.FromJson<DataWrapper>(json);
                playerData = wrapper.playerData;
                gameConfig = wrapper.gameConfig;
                saveData = wrapper.saveData;
            }
            catch(Exception e)
            {
                IfDefaultDate();
            }
        }
    }

    // 设置默认值以防新游戏或者数据损坏
    private void IfDefaultDate()
    {
        playerData = new PlayerData { };
        gameConfig = new GameConfig { };
        saveData = new SaveData { };
    }

    [SerializeField]
    private class DataWrapper
    {
        public PlayerData playerData;
        public GameConfig gameConfig;
        public SaveData saveData;
    }
}
