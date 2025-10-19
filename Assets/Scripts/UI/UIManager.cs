using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private UIMessenger messenger;
    [SerializeField] private UILoading loading;
    [SerializeField] private List<UITask> tasks = new List<UITask>();
    [SerializeField] private Text taskText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeModules();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 初始化子模块
    private void InitializeModules()
    {
        messenger?.Initialize();
        loading?.Initialize();
    }

    // 提示文本
    public static void ShowTip(string message) => Instance.messenger?.ShowTip(message);

    // 加载界面
    public static void ShowLoading(string status) => Instance.loading?.Show(status);
    public static void UpdateLoadingProgress(float progress) => Instance.loading?.UpdateProgress(progress);
    public static void UpdateLoadingStatus(string status) => Instance.loading?.UpdateStatus(status);
    public static void HideLoading() => Instance.loading?.Hide();

}