using UnityEngine;
using UnityEngine.UI;

public class UILoading : MonoBehaviour
{
    [Header("加载界面配置")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;
    [SerializeField] private Text percentText;
    [SerializeField] private Text statusText;

    // 初始化
    public void Initialize()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (progressBar == null) Debug.LogWarning("加载进度条未配置！");
        if (percentText == null) Debug.LogWarning("百分比文本未配置！");
        if (statusText == null) Debug.LogWarning("状态文本未配置！");
    }

    // 显示加载界面
    public void Show(string status = "正在加载...")
    {
        if (loadingPanel == null) return;
        loadingPanel.SetActive(true);
        UpdateStatus(status);
        UpdateProgress(0);
    }

    // 更新加载进度
    public void UpdateProgress(float progress)
    {
        float clamped = Mathf.Clamp01(progress);
        if (progressBar != null) progressBar.value = clamped;
        if (percentText != null) percentText.text = $"{(int)(clamped * 100)}%";
    }

    // 更新状态文本
    public void UpdateStatus(string status)
    {
        if (statusText != null) statusText.text = status;
    }

    // 隐藏加载界面
    public void Hide()
    {
        if (loadingPanel != null) loadingPanel.SetActive(false);
    }
}