using UnityEngine;
using UnityEngine.SceneManagement;
using System.Reflection;

public class SceneUIMediator : MonoBehaviour
{
    private SceneController sceneController;
    private FieldInfo loadingOperationField;
    private bool isLoading = false;

    private void Awake()
    {
        sceneController = SceneController.instance;
        if (sceneController == null)
        {
            Debug.LogError("未找到SceneController！");
            return;
        }

        // 反射获取加载进度
        loadingOperationField = typeof(SceneController).GetField(
            "loadingOperation", BindingFlags.NonPublic | BindingFlags.Instance);

        // 监听场景事件
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        if (isLoading && loadingOperationField != null)
        {
            AsyncOperation op = loadingOperationField.GetValue(sceneController) as AsyncOperation;
            if (op != null)
            {
                float progress = Mathf.Clamp01(op.progress / 0.9f);
                UIManager.UpdateLoadingProgress(progress);

                if (op.progress >= 0.9f)
                {
                    UIManager.UpdateLoadingStatus("即将进入场景...");
                }
            }
        }
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.name != "LoadingScene")
        {
            isLoading = true;
            UIManager.ShowLoading("准备加载场景...");
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "LoadingScene")
        {
            UIManager.UpdateLoadingStatus("正在加载目标场景...");
        }
        else if (isLoading)
        {
            isLoading = false;
            UIManager.HideLoading();
            UIManager.ShowSuccessTip($"已进入{scene.name}");
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}