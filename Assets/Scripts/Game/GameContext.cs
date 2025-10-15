using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GameContext : MonoBehaviour
{
    public static GameContext Instance { get; private set; }

    // 在Inspector中配置所有Flag的SO资源
    [SerializeField] private List<Flag> allFlags;

    public FlagService FlagService { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitFlagService();

    }

    // 初始化FlagService
    private void InitFlagService()
    {
        FlagService = new FlagService();
        FlagService.Initialize(allFlags);
    }
}