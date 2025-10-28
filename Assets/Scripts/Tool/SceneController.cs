using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance { get; private set; }

    private string currentSceneName;
    private string targetSceneName;
    private AsyncOperation loadingOperation;
    public GameObject background;
    public float fadeInDuration = 0.8f;
    void Awake()
    {
        // 单例模式
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        currentSceneName = SceneManager.GetActiveScene().name;
    }

    public string GatherCurrentSceneName()
    {
        return currentSceneName;
    }

    // 切换到目标场景（通过中转场景）
    public void LoadSceneWithLoading(string _sceneName)
    {
        targetSceneName = _sceneName;
        Camera.main.allowMSAA = false;
        DOTweenUIUtility.UI_FadeIn(background, fadeInDuration);

        // 启动加载协程
        StartCoroutine(LoadSceneRoutine());
    }

    // 直接切换场景（无中转）
    public void LoadSceneDirect(string _sceneName)
    {
        SceneManager.LoadScene(_sceneName);
        currentSceneName = _sceneName;
    }

    // 重新加载当前场景
    public void ReloadCurrentScene() => LoadSceneWithLoading(currentSceneName);
    public void QuitGame() => Application.Quit();

    private IEnumerator LoadSceneRoutine()
    {
        yield return new WaitForSeconds(fadeInDuration);
        if (currentSceneName != "LoadingScene")
        {
            AsyncOperation loadLoadingScene = SceneManager.LoadSceneAsync("LoadingScene");
            loadLoadingScene.allowSceneActivation = true;

            // 等待中转场景加载完成
            while (!loadLoadingScene.isDone)
            {
                yield return null;
            }
        }

        // 开始异步加载目标场景
        loadingOperation = SceneManager.LoadSceneAsync(targetSceneName);
        loadingOperation.allowSceneActivation = false;

        float progress = 0f;

        // 监控加载进度
        while (!loadingOperation.isDone)
        {
            progress = Mathf.Clamp01(loadingOperation.progress / 0.9f); // Unity的progress最大到0.9

            // 当加载接近完成时
            if (loadingOperation.progress >= 0.9f)
            {
                // 这里可以添加额外条件，比如等待用户输入或定时器
                // 示例：等待2秒再切换场景
                yield return new WaitForSeconds(0.2f);
                currentSceneName = targetSceneName;
                loadingOperation.allowSceneActivation = true;
            }

            yield return null;
        }
        DOTweenUIUtility.UI_FadeOut(background, fadeInDuration);
        Camera.main.allowMSAA = true;
        // 清理资源
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }
}
