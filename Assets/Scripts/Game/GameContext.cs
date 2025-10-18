using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GameContext : MonoBehaviour
{
    public static GameContext Instance { get; private set; }

    // 在Inspector中配置所有Flag的SO资源
    [SerializeField] private List<Flag> allFlags;
    [SerializeField] private List<CursorSO> allCursorsos;
    [SerializeField] private SaveConfig saveConfig;
    [SerializeField] private CursorType defaultCursorType = CursorType.Default;
    [SerializeField] public DiaLogManager DiaLogManager;
    public FlagService FlagService { get; private set; }
    public CursorService CursorService { get; private set; }
    public SaveLoadService SaveLoadService { get; private set; }
    public PackageService PackageService { get; private set; }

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
        InitCursorService();
        InitSaveLoadService();
        InitPackageService();
    }

    // 初始化FlagService
    private void InitFlagService()
    {
        FlagService = new FlagService();
        FlagService.Initialize(allFlags);
    }

    private void InitCursorService()
    {
        CursorService = new CursorService();
        CursorService.Initialize(allCursorsos, defaultCursorType);
    }

    private void InitSaveLoadService()
    {
        SaveLoadService = new SaveLoadService();
        SaveLoadService.Initialize(saveConfig);
    }

    private void InitPackageService()
    {
        PackageService = new PackageService();
    }
}