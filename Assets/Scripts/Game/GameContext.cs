using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class GameContext : MonoBehaviour
{
    public static GameContext Instance { get; private set; }

    // 在Inspector中配置所有Flag的SO资源
    [Header("旗帜配置")]
    [SerializeField] private List<Flag> allFlags;
    [Header("光标配置")]
    [SerializeField] private List<CursorSO> allCursorsos;
    [SerializeField] private SaveConfig saveConfig;
    [SerializeField] private CursorType defaultCursorType = CursorType.Default;
    [Header("物品配置")]
    [SerializeField] private List<GameObject> allSceneItems;
    [SerializeField] private List<GameObject> allPackageItems;
    [SerializeField] public Material outlineMaterial;
    [Header("Wwise配置")]
    [SerializeField] private WwiseEventConfig eventConfig;
    [Header("UI配置")]
    [SerializeField] private PackageUI packageUI;
    [SerializeField] public UIAP apUI;
    [SerializeField] public DiaLogManager DiaLogManager;
    [SerializeField] public SetUI setUI;
    public FlagService FlagService { get; private set; }
    public CursorService CursorService{ get; private set; }
    public ItemService ItemService { get; private set; }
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
        InitItemService();
        InitPackageService();
        InitWwiseEvents();
        WwiseManager.Init();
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
    private void InitItemService()
    {
        ItemService = new ItemService();
        ItemService.Initialize(allSceneItems, allPackageItems);
    }

    private void InitPackageService()
    {
        PackageService = new PackageService();
    }
    private void InitWwiseEvents()
    {
        WwiseManager.Init();
        WwiseEvents.Init(eventConfig);
        EventCenter.AddListener<float>(GameEvents.OnVolumeChanged, GameDataManager.SetAllvolume);
        EventCenter.AddListener<float>(GameEvents.OnEffectVolumeChanged, GameDataManager.SetSfxvolume);
        EventCenter.AddListener<float>(GameEvents.OnBGMVolumeChanged, GameDataManager.SetMusicvolume);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            packageUI.gameObject.SetActive(!packageUI.gameObject.activeSelf);
            packageUI.UpdateUI();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            setUI.gameObject.SetActive(true);
        }
    }
}