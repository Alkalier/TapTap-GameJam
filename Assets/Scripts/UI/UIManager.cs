using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager instance { get; private set; }

    // 存储已加载的面板（键：类型，值：实例）
    private Dictionary<UIPanel.PanelType, UIPanel> panelDict = new Dictionary<UIPanel.PanelType, UIPanel>();

    // 全局UI根节点
    [SerializeField] private Transform globalUIRoot;


    private void Awake()
    {
        // 单例模式
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            if (globalUIRoot != null)
                DontDestroyOnLoad(globalUIRoot.gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // 注册面板
    public void RegisterPanel(UIPanel panel)
    {
        if (panel == null) return;

        var type = panel.panelType;
        if (!panelDict.ContainsKey(type))
        {
            panelDict.Add(type, panel);
            panel.Init();

            if (panel.isGlobal && globalUIRoot != null)
                panel.transform.SetParent(globalUIRoot);
        }
    }

    // 显示指定面板
    public void ShowPanel(UIPanel.PanelType type)
    {
        if (panelDict.TryGetValue(type, out var panel))
            panel.OnShow();
    }

    // 隐藏指定面板
    public void HidePanel(UIPanel.PanelType type)
    {
        if (panelDict.TryGetValue(type, out var panel))
            panel.OnHide();
    }

    // 获取面板实例
    public T GetPanel<T>(UIPanel.PanelType type) where T : UIPanel
    {
        return panelDict.TryGetValue(type, out var panel) ? panel as T : null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var panelsToRemove = new List<UIPanel.PanelType>();
        foreach (var kvp in panelDict)
        {
            if (!kvp.Value.isGlobal)
            {
                panelsToRemove.Add(kvp.Key);
                Destroy(kvp.Value.gameObject);
            }
        }

        foreach (var type in panelsToRemove)
            panelDict.Remove(type);

        var newPanels = FindObjectsOfType<UIPanel>(true);
        foreach (var panel in newPanels)
        {
            if (!panelDict.ContainsKey(panel.panelType))
                RegisterPanel(panel);
        }

        if (scene.name != "LoadingScene")
            HidePanel(UIPanel.PanelType.Loading);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}