using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIMessenger : MonoBehaviour
{
    // 用于显示提示文本的预制体，确保预制体包含一个 Text 组件
    [SerializeField] private GameObject textPromptPrefab;
    // 提示文本显示的时长，单位为秒
    [SerializeField] private float displayDuration = 3f;

    /// <summary>
    /// 显示文本提示的方法。
    /// 实例化提示文本预制体，设置文本内容，然后在指定时间后销毁。
    /// </summary>
    /// <param name="message">要显示的文本内容</param>
    public void ShowTextPrompt(string message)
    {
        if (textPromptPrefab == null)
        {
            Debug.LogError("提示文本预制体未设置！");
            return;
        }

        // 实例化提示文本预制体
        GameObject promptInstance = Instantiate(textPromptPrefab, transform);

        // 获取预制体中的 Text 组件并设置文本内容
        Text promptText = promptInstance.GetComponent<Text>();
        if (promptText != null)
        {
            promptText.text = message;
        }
        else
        {
            Debug.LogError("提示文本预制体中未找到 Text 组件！");
            Destroy(promptInstance);
            return;
        }

        // 启动协程，在指定时间后销毁提示文本
        StartCoroutine(DestroyPromptAfterDelay(promptInstance, displayDuration));
    }

    /// <summary>
    /// 延迟销毁提示文本的协程。
    /// 在等待指定的时间后，销毁传入的提示文本游戏对象。
    /// </summary>
    /// <param name="promptObject">要销毁的提示文本游戏对象</param>
    /// <param name="delay">延迟的时间，单位为秒</param>
    private IEnumerator DestroyPromptAfterDelay(GameObject promptObject, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(promptObject);
    }
}