using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private UIMessenger messenger;
    [SerializeField] private UILoading loading;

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
    public static void ShowSuccessTip(string message) => Instance.messenger?.ShowSuccess(message);
    public static void ShowFailTip(string message) => Instance.messenger?.ShowFail(message);

    // 加载界面
    public static void ShowLoading(string status) => Instance.loading?.Show(status);
    public static void UpdateLoadingProgress(float progress) => Instance.loading?.UpdateProgress(progress);
    public static void UpdateLoadingStatus(string status) => Instance.loading?.UpdateStatus(status);
    public static void HideLoading() => Instance.loading?.Hide();
}